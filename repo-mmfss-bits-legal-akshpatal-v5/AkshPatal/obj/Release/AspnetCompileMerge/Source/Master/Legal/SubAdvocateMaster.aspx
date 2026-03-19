<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/AkshPatal.Master" AutoEventWireup="true"
    CodeBehind="SubAdvocateMaster.aspx.cs" Inherits="AkshPatal.Master.Legal.SubAdvocateMaster" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <%--<script type="text/javascript">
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
    </script>--%>
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table width="100%">
                <tr align="left" valign="top" class="td_Subtitle">
                    <td align="left" valign="top" class="td_Subtitle">
                        <asp:Label ID="lblCode" runat="server" Text="Code"></asp:Label>
                    </td>
                    <td align="left" class="td_Subtitle">
                        <asp:Label ID="Label4" runat="server" Text=":"></asp:Label>
                    </td>
                    <td colspan="3" class="td_Subtitle">
                        <asp:TextBox ID="txtcode" MaxLength="15" Enabled="false" CssClass="txtwidth" runat="server"
                            TabIndex="1"></asp:TextBox>
                    </td>
                    <%--<td colspan="2" rowspan="6">
                        <div class="divcss">
                            <table border="1px" width="100%" style="border: thin solid #C0C0C0">
                                <tr>
                                    <td class="td_Subtitle">
                                        GL Code
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lblGlCode" runat="server" CssClass="Text" AutoPostBack="True" ViewStateMode="Enabled"
                                            Width="100px"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="td_Subtitle">
                                        Sub GL Code
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lblSubGlCode" runat="server" CssClass="Text" Width="100px" AutoPostBack="True"
                                            ViewStateMode="Enabled"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="td_Subtitle">
                                        Party Code
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lblPartyCode" runat="server" CssClass="Text" Width="100px" AutoPostBack="True"
                                            ViewStateMode="Enabled"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="td_Subtitle">
                                        Name
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lblName" runat="server" CssClass="Text" Width="100px" AutoPostBack="True"
                                            ViewStateMode="Enabled"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="td_Subtitle">
                                        Certificate Name
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lblCertificateName" runat="server" CssClass="Text" Width="100px" AutoPostBack="True"
                                            ViewStateMode="Enabled"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="td_Subtitle">
                                        Phone
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lblPhone" runat="server" CssClass="Text" Width="100px" AutoPostBack="True"
                                            ViewStateMode="Enabled"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="td_Subtitle">
                                        Premesis
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lblPremises" runat="server" CssClass="Text" Width="100px" AutoPostBack="True"
                                            ViewStateMode="Enabled"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="td_Subtitle">
                                        PostBox No.
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lblPostBoxNo" runat="server" CssClass="Text" Width="100px" AutoPostBack="True"
                                            ViewStateMode="Enabled"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="td_Subtitle">
                                        Road Name
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lblRoadName" runat="server" CssClass="Text" Width="100px" AutoPostBack="True"
                                            ViewStateMode="Enabled"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="td_Subtitle">
                                        Place Landmark
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lblPlaceLandMark" runat="server" CssClass="Text" Width="100px" AutoPostBack="True"
                                            ViewStateMode="Enabled"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="td_Subtitle">
                                        City/Village
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lblCITY_VILLAGE" runat="server" CssClass="Text" Width="100px" AutoPostBack="True"
                                            ViewStateMode="Enabled"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="td_Subtitle">
                                        Taluka
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lblTALUK" runat="server" CssClass="Text" Width="100px" AutoPostBack="True"
                                            ViewStateMode="Enabled"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="td_Subtitle">
                                        District
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lblDISTRICT" runat="server" CssClass="Text" Width="100px" AutoPostBack="True"
                                            ViewStateMode="Enabled"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="td_Subtitle">
                                        State
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lblSTATE" runat="server" CssClass="Text" Width="100px" AutoPostBack="True"
                                            ViewStateMode="Enabled"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="td_Subtitle">
                                        Pincode
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lblPINCODE" runat="server" CssClass="Text" Width="100px" AutoPostBack="True"
                                            ViewStateMode="Enabled"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="td_Subtitle">
                                        CST No.
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lblCST" runat="server" CssClass="Text" Width="100px" AutoPostBack="True"
                                            ViewStateMode="Enabled"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="td_Subtitle">
                                        ST No.
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lblST" runat="server" CssClass="Text" Width="100px" AutoPostBack="True"
                                            ViewStateMode="Enabled"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="td_Subtitle">
                                        Contact Person
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lblCONTACT" runat="server" CssClass="Text" Width="100px" AutoPostBack="True"
                                            ViewStateMode="Enabled"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="td_Subtitle">
                                        ITAX PAN No.
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lblITAX_PAN" runat="server" CssClass="Text" Width="100px" AutoPostBack="True"
                                            ViewStateMode="Enabled"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </td>--%>
                </tr>
                <tr align="left" valign="top" class="td_Subtitle">
                    <td align="left" valign="top" class="td_Subtitle">
                        Full Name
                    </td>
                    <td align="left" class="td_Subtitle">
                        :
                    </td>
                    <td align="left" class="td_Subtitle">
                        First<br />
                        <asp:TextBox ID="txtFirstName" CssClass="txtwidth" runat="server" TabIndex="2"></asp:TextBox>
                    </td>
                    <td align="left" class="td_Subtitle">
                        Middle<br />
                        <asp:TextBox ID="txtMiddleName" CssClass="txtwidth" runat="server" TabIndex="3"></asp:TextBox>
                    </td>
                    <td align="left" class="td_Subtitle">
                        Last<br />
                        <asp:TextBox ID="txtLastName" CssClass="txtwidth" runat="server" TabIndex="4"></asp:TextBox>
                    </td>
                </tr>
                <%--<tr align="left" valign="top" class="td_Subtitle">
                    <td>
                        <asp:HiddenField ID="HiddenField1" runat="server" />
                    </td>
                    <td>
                    </td>
                    <td align="left" valign="top" class="td_Subtitle" colspan="3">
                        <asp:LinkButton ID="lnkAdvocateAccount" runat="server" Text="Link With Account" OnClick="lnkAdvocateAccount_Click"
                            TabIndex="5"></asp:LinkButton>
                        <ACKT:ModalPopupExtender ID="ModalPopupAcc" runat="server" PopupControlID="PanelAdvocateAcc"
                            BackgroundCssClass="modalBackground" Enabled="True" DropShadow="False" TargetControlID="HiddenField1">
                        </ACKT:ModalPopupExtender>
                    </td>
                </tr>--%>
                <tr align="left" valign="top" class="td_Subtitle">
                    <td align="left" valign="top" class="td_Subtitle">
                        Constitution
                    </td>
                    <td align="left" class="td_Subtitle">
                        :
                    </td>
                    <td align="left" colspan="3" class="td_Subtitle">
                        <asp:DropDownList ID="ddlConstitution" CssClass="DropWondStyleMast" runat="server"
                            TabIndex="6">
                            <asp:ListItem Text="Please Select" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:Label ID="Label2" runat="server" Text="*" ForeColor="Red"></asp:Label>
                    </td>
                </tr>
                <tr align="left" valign="top" class="td_Subtitle">
                    <td align="left" valign="top" class="td_Subtitle">
                        Contact Person
                    </td>
                    <td align="left" class="td_Subtitle">
                        :
                    </td>
                    <td align="left" colspan="3" class="td_Subtitle">
                        If Company<br />
                        <asp:TextBox ID="txtContactPerson" CssClass="txtwidth" runat="server" TabIndex="7"></asp:TextBox>
                    </td>
                </tr>
                <tr align="left" valign="top" class="td_Subtitle">
                    <td>
                    </td>
                    <td>
                    </td>
                    <td align="left" class="td_Subtitle">
                        PAN No<br />
                        <asp:TextBox ID="txtPanNo" CssClass="txtwidth" runat="server" TabIndex="8"></asp:TextBox>
                    </td>
                    <td align="left" class="td_Subtitle">
                        CST No<br />
                        <asp:TextBox ID="txtCstNo" CssClass="txtwidth" runat="server" TabIndex="9"></asp:TextBox>
                    </td>
                    <td align="left" class="td_Subtitle">
                        ST No<br />
                        <asp:TextBox ID="txtStNo" CssClass="txtwidth" runat="server" TabIndex="10"></asp:TextBox>
                    </td>
                </tr>
                <tr align="left" valign="top" class="td_Subtitle">
                    <td align="left" valign="top" class="td_Subtitle">
                        Address
                    </td>
                    <td align="left" valign="top" class="td_Subtitle">
                        :
                    </td>
                    <td align="left" valign="top" class="td_Subtitle">
                        Road Name<br />
                        <asp:TextBox ID="txtRoadName" CssClass="txtwidth" runat="server" TabIndex="11"></asp:TextBox>
                    </td>
                    <td align="left" valign="top" class="td_Subtitle">
                        Premises<br />
                        <asp:TextBox ID="txtPremises" CssClass="txtwidth" runat="server" TabIndex="12"></asp:TextBox>
                    </td>
                    <td align="left" valign="top" class="td_Subtitle">
                        LandMark<br />
                        <asp:TextBox ID="txtLandMark" CssClass="txtwidth" runat="server" TabIndex="13"></asp:TextBox>
                    </td>
                    <td align="left" valign="top" class="td_Subtitle" width="15%">
                        <%--Post Office Name<br />
                        <asp:TextBox ID="txtPostOfficeName" CssClass="txtwidth" runat="server" TabIndex="14"></asp:TextBox>--%>
                    </td>
                    <td align="left" valign="top" class="td_Subtitle" width="15%">
                        <%--PinCode<br />
                        <asp:TextBox ID="txtPinCode" CssClass="txtwidth" runat="server" TabIndex="15"></asp:TextBox>--%>
                    </td>
                </tr>
                <tr>
                    <td>
                    </td>
                    <td>
                    </td>
                    <td align="left" valign="top" class="td_Subtitle">
                        Post Office Name<br />
                        <asp:TextBox ID="txtPostOfficeName" CssClass="txtwidth" runat="server" TabIndex="14"></asp:TextBox>
                    </td>
                    <td align="left" valign="top" class="td_Subtitle">
                        PinCode<br />
                        <asp:TextBox ID="txtPinCode" CssClass="txtwidth" runat="server" TabIndex="15"></asp:TextBox>
                    </td>
                </tr>
                <tr align="left" valign="top" class="td_Subtitle">
                    <td>
                    </td>
                    <td>
                    </td>
                    <td align="left" valign="top" class="td_Subtitle">
                        State<asp:Label ID="Label3" runat="server" Text="*" ForeColor="Red"></asp:Label><br />
                        <asp:DropDownList ID="ddlState" CssClass="DropWondStyleMast" runat="server" OnSelectedIndexChanged="ddlState_SelectedIndexChanged"
                            AutoPostBack="True" TabIndex="16">
                            <asp:ListItem Text="Please Select" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td align="left" valign="top" class="td_Subtitle">
                        District<br />
                        <asp:DropDownList ID="ddlDistrict" CssClass="DropWondStyleMast" runat="server" OnSelectedIndexChanged="ddlDistrict_SelectedIndexChanged"
                            AutoPostBack="True" TabIndex="17">
                            <asp:ListItem Text="Please Select" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td align="left" valign="top" class="td_Subtitle">
                        Taluka<br />
                        <asp:DropDownList ID="ddlTaluka" CssClass="DropWondStyleMast" runat="server" OnSelectedIndexChanged="ddlTaluka_SelectedIndexChanged"
                            AutoPostBack="True" TabIndex="18">
                            <asp:ListItem Text="Please Select" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td align="left" valign="top" class="td_Subtitle">
                        <%--Village<br />
                        <asp:DropDownList ID="ddlVillage" CssClass="DropWondStyleMast" runat="server" AutoPostBack="True"
                            TabIndex="19">
                            <asp:ListItem Text="Please Select" Value="0"></asp:ListItem>
                        </asp:DropDownList>--%>
                    </td>
                </tr>
                <tr>
                    <td>
                    </td>
                    <td>
                    </td>
                    <td align="left" valign="top" class="td_Subtitle">
                        Village<br />
                        <asp:DropDownList ID="ddlVillage" CssClass="DropWondStyleMast" runat="server" AutoPostBack="True"
                            TabIndex="19">
                            <asp:ListItem Text="Please Select" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr align="left" valign="top" class="td_Subtitle">
                    <td align="left" valign="top" class="td_Subtitle">
                        Contact Numbers
                    </td>
                    <td align="left" valign="top" class="td_Subtitle">
                        :
                    </td>
                    <td align="left" valign="top" class="td_Subtitle">
                        Residence Phone No<br />
                        <asp:TextBox ID="txtResidencePhoneNo" CssClass="txtwidth" runat="server" TabIndex="20"></asp:TextBox>
                    </td>
                    <td align="left" valign="top" class="td_Subtitle">
                        Mobile No<br />
                        <asp:TextBox ID="txtMobileNo" CssClass="txtwidth" runat="server" TabIndex="21"></asp:TextBox>
                    </td>
                </tr>
                <tr align="left" valign="top" class="td_Subtitle">
                    <td align="left" valign="top" class="td_Subtitle">
                        Advocate Type
                    </td>
                    <td align="left" valign="top" class="td_Subtitle">
                        :
                    </td>
                    <td align="left" colspan="3" class="td_Subtitle">
                        <asp:DropDownList ID="ddlAdvocateType" CssClass="DropWondStyleMast" AutoPostBack="True"
                            runat="server" TabIndex="6">
                            <asp:ListItem Text="Select Type" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:Label ID="Label6" runat="server" Text="*" ForeColor="Red"></asp:Label>
                    </td>
                </tr>
                <%--<tr align="left" valign="top" class="td_Subtitle">
                    <td align="left" valign="top" class="td_Subtitle">
                        Type Of Firm
                    </td>
                    <td align="left" valign="top" class="td_Subtitle">
                        :
                    </td>
                    <td align="left" colspan="3" class="td_Subtitle">
                        <asp:DropDownList ID="ddlFirmType" CssClass="DropWondStyleMast" AutoPostBack="True"
                            runat="server" TabIndex="6">
                            <asp:ListItem Text="Select Type" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:Label ID="Label5" runat="server" Text="*" ForeColor="Red"></asp:Label>
                    </td>
                </tr>--%>
                <%--<tr align="left" valign="top" class="td_Subtitle">
                    <td align="left" valign="top" class="td_Subtitle">
                        Advocate Type Description
                    </td>
                    <td align="left" valign="top" class="td_Subtitle">
                        :
                    </td>
                    <td align="left" colspan="3" class="td_Subtitle">
                        <asp:TextBox ID="txtAdvDesc" CssClass="txtwidth" runat="server" TabIndex="20"></asp:TextBox>
                    </td>
                </tr>--%>
                <%--<tr align="left" valign="top" class="td_Subtitle">
                    <td>
                    </td>
                    <td>
                    </td>
                    <td colspan="3" align="left" valign="top" class="td_Subtitle">
                        <span style="color: gray">“ Jurisdiction branch shown below are connected to State above”</span><br />
                        <div style="border: 1px solid #000000; height: 100px; overflow: auto; width: 60%;"
                            class="divcss">
                            <asp:CheckBox ID="chkSelectAll" runat="server" Text="Select All" OnCheckedChanged="chkSelectAll_CheckedChanged"
                                AutoPostBack="True" TabIndex="22" /><br />
                            <asp:CheckBoxList ID="ddlJurisdiction" runat="server" OnSelectedIndexChanged="ddlJurisdiction_SelectedIndexChanged"
                                TabIndex="23">
                            </asp:CheckBoxList>
                            <br />
                        </div>
                        <span>“ Please link multiple OR single jurisdictions to the above Advocate”</span><br />
                        <br />
                        <asp:CheckBoxList ID="ChkListJurisdictionFormData" Visible="false" runat="server"
                            TabIndex="24">
                        </asp:CheckBoxList>
                        <br />
                    </td>
                </tr>--%>
                <tr align="left" valign="top" class="td_Subtitle">
                    <td>
                    </td>
                    <td>
                    </td>
                    <td colspan="3" align="left" valign="top" class="td_Subtitle">
                        <asp:Label ID="LblMS" runat="server" Visible="false" Text="“ The above advocate will shown to the users for transaction between selected start & end date”"></asp:Label>
                    </td>
                </tr>
                <tr align="left" valign="top" class="td_Subtitle">
                    <td align="left" valign="top" class="td_Subtitle">
                        &nbsp;
                    </td>
                    <td align="left" valign="top" class="td_Subtitle">
                        &nbsp;
                    </td>
                    <td align="left" valign="top" class="td_Subtitle">
                        <asp:CheckBox ID="chlDisable" runat="server" TabIndex="27" Visible="False" Text=": Forcefully Disable"
                            AutoPostBack="True" OnCheckedChanged="chlDisable_CheckedChanged" />
                    </td>
                </tr>
                <tr valign="top" class="td_Subtitle">
                    <td>
                        <asp:Label ID="lblDate" Visible="false" runat="server" Text="Select Date"></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="Label1" Visible="false" runat="server" Text=":"></asp:Label>
                    </td>
                    <td colspan="2">
                        <asp:TextBox ID="txtDate" CssClass="txtwidth" Visible="false" runat="server"></asp:TextBox><asp:ImageButton
                            Visible="false" ID="imgDate" runat="server" ImageUrl="~/Images/cal.gif" />
                        <ACKT:CalendarExtender ID="CalendarExtender1" PopupButtonID="imgDate" TargetControlID="txtDate"
                            Format="dd/MM/yyyy" runat="server">
                        </ACKT:CalendarExtender>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
