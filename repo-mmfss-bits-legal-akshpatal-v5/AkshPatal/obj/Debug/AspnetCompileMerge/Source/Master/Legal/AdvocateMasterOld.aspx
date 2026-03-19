<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/AkshPatal.Master" AutoEventWireup="true"
    CodeBehind="AdvocateMasterOld.aspx.cs" Inherits="AkshPatal.Master.Legal.AdvocateMasterOld" %>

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
                    <td colspan="2" rowspan="6">
                        <div class="divcss" id="Dv_GLBlock" runat="server" visible="false">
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
                    </td>
                </tr>
                <tr align="left" valign="top" class="td_Subtitle">
                    <td align="left" valign="top" class="td_Subtitle">
                        Full Name
                    </td>
                    <td align="left" class="td_Subtitle">
                        :
                    </td>
                    <td align="left" class="td_Subtitle">
                        First/Compny<br />
                        <asp:TextBox ID="txtFirstName" CssClass="txtwidth" runat="server" TabIndex="2" MaxLength="50"></asp:TextBox>
                    </td>
                    <td align="left" class="td_Subtitle">
                        Middle<br />
                        <asp:TextBox ID="txtMiddleName" CssClass="txtwidth" runat="server" TabIndex="3" MaxLength="50"></asp:TextBox>
                    </td>
                    <td align="left" class="td_Subtitle">
                        Last<br />
                        <asp:TextBox ID="txtLastName" CssClass="txtwidth" runat="server" TabIndex="4" MaxLength="50"></asp:TextBox>
                    </td>
                </tr>
                <tr align="left" valign="top" class="td_Subtitle">
                    <td>
                        <asp:HiddenField ID="HiddenField1" runat="server" />
                    </td>
                    <td>
                    </td>
                    <td align="left" valign="top" class="td_Subtitle" colspan="3">
                        <asp:LinkButton ID="lnkAdvocateAccount" runat="server" Visible="false" Text="Link With Account"
                            OnClick="lnkAdvocateAccount_Click" TabIndex="5"></asp:LinkButton>
                        <ACKT:ModalPopupExtender ID="ModalPopupAcc" runat="server" PopupControlID="PanelAdvocateAcc"
                            BackgroundCssClass="modalBackground" Enabled="True" DropShadow="False" TargetControlID="HiddenField1">
                        </ACKT:ModalPopupExtender>
                    </td>
                </tr>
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
                        <asp:TextBox ID="txtPanNo" CssClass="txtwidth" runat="server" TabIndex="8" MaxLength="10"></asp:TextBox>
                        <br />
                        <asp:RegularExpressionValidator ID="reg" runat="server" ControlToValidate="txtPanNo"
                            Display="Static" ErrorMessage="Invalid PAN Number" ForeColor="Red" ValidationExpression="[A-Z]{5}\d{4}[A-Z]{1}"
                            ValidationGroup="UAD"></asp:RegularExpressionValidator>
                    </td>
                    <td align="left" class="td_Subtitle">
                        CST No<br />
                        <asp:TextBox ID="txtCstNo" CssClass="txtwidth" runat="server" TabIndex="9" MaxLength="50"></asp:TextBox>
                    </td>
                    <td align="left" class="td_Subtitle">
                        ST No<br />
                        <asp:TextBox ID="txtStNo" CssClass="txtwidth" runat="server" TabIndex="10" MaxLength="50"></asp:TextBox>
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
                        <asp:TextBox ID="txtRoadName" CssClass="txtwidth" runat="server" TabIndex="11" MaxLength="200"></asp:TextBox>
                    </td>
                    <td align="left" valign="top" class="td_Subtitle">
                        Premises<br />
                        <asp:TextBox ID="txtPremises" CssClass="txtwidth" runat="server" TabIndex="12" MaxLength="100"></asp:TextBox>
                    </td>
                    <td align="left" valign="top" class="td_Subtitle">
                        LandMark<br />
                        <asp:TextBox ID="txtLandMark" CssClass="txtwidth" runat="server" TabIndex="13" MaxLength="100"></asp:TextBox>
                    </td>
                    <td align="left" valign="top" class="td_Subtitle">
                        Post Office Name<br />
                        <asp:TextBox ID="txtPostOfficeName" CssClass="txtwidth" runat="server" TabIndex="14" MaxLength="50"></asp:TextBox>
                    </td>
                    <td align="left" valign="top" class="td_Subtitle">
                        PinCode<br />
                        <asp:TextBox ID="txtPinCode" CssClass="txtwidth" runat="server" TabIndex="15" MaxLength="50"></asp:TextBox>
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
                        <asp:TextBox ID="txtResidencePhoneNo" CssClass="txtwidth" runat="server" TabIndex="20"
                            MaxLength="15"></asp:TextBox>
                        <br />
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="txtResidencePhoneNo"
                            Display="Static" EnableClientScript="true" ErrorMessage="Invalid Phone No" ForeColor="Red"
                            ValidationExpression="\d+" ValidationGroup="UAD" />
                    </td>
                    <td align="left" valign="top" class="td_Subtitle">
                        Mobile No<br />
                        <asp:TextBox ID="txtMobileNo" CssClass="txtwidth" runat="server" TabIndex="21" MaxLength="12"></asp:TextBox>
                        <br />
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtMobileNo"
                            Display="Static" EnableClientScript="true" ErrorMessage="Invalid Mobile No" ForeColor="Red"
                            ValidationExpression="\d+" ValidationGroup="UAD" />
                    </td>
                    <td align="left" valign="top" class="td_Subtitle">
                        Email ID<br />
                        <asp:TextBox ID="txtEmailId" CssClass="txtwidth" runat="server" TabIndex="21" MaxLength="50"></asp:TextBox>
                        <br />
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ControlToValidate="txtEmailId"
                            Display="Static" EnableClientScript="true" ErrorMessage="Invalid Email" ForeColor="Red"
                            ValidationExpression="^[a-zA-Z0-9+_.-]+@[a-zA-Z0-9.-]+$" ValidationGroup="UAD" />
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
                <tr align="left" valign="top" class="td_Subtitle">
                    <td align="left" valign="top" class="td_Subtitle">
                        <br />
                        Registration State
                    </td>
                    <td align="left" valign="top" class="td_Subtitle">
                        <br />
                        :
                    </td>
                    <td align="left" valign="top" class="td_Subtitle">
                        <br />
                        <asp:DropDownList ID="ddlRegState" runat="server">
                        </asp:DropDownList>
                    </td>
                    <td align="left" class="td_Subtitle">
                        Bar Council No
                        <br />
                        <asp:TextBox ID="txtCounsilNo" CssClass="txtwidth" runat="server" MaxLength="200"></asp:TextBox>
                    </td>
                </tr>
                <tr align="left" valign="top" class="td_Subtitle" runat="server">
                    <td align="left" valign="top" class="td_Subtitle">
                        <br />
                        Passport No
                    </td>
                    <td align="left" valign="top" class="td_Subtitle">
                        <br />
                        :
                    </td>
                    <td align="left" class="td_Subtitle">
                        <br />
                        <asp:TextBox ID="txtPassPortNo" runat="server" MaxLength="20"></asp:TextBox>
                    </td>
                    <td align="left" valign="top" class="td_Subtitle">
                        Aadhar No<br />
                        <asp:TextBox ID="txtAadharNo" CssClass="txtwidth" runat="server" TabIndex="21" MaxLength="12"
                            onchange="fnValidateAdharNumber(event);" onkeypress="return isNumberKey(event);"
                            onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                    </td>
                </tr>
                <tr align="left" valign="top" class="td_Subtitle" runat="server" id="trPassportUpload"
                    visible="false">
                    <td align="left" valign="top" class="td_Subtitle">
                        Passport Copy
                    </td>
                    <td align="left" valign="top" class="td_Subtitle">
                        :
                    </td>
                    <td align="left" colspan="3" class="td_Subtitle">
                        <asp:FileUpload ID="fuPassPort" runat="server" />
                        <asp:Label ID="lblPPImg" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr align="left" valign="top" class="td_Subtitle" runat="server" id="trPassportDownload"
                    visible="false">
                    <td align="left" valign="top" class="td_Subtitle">
                        Click to View Passport Copy
                    </td>
                    <td align="left" valign="top" class="td_Subtitle">
                        :
                    </td>
                    <td align="left" colspan="8" class="td_Subtitle">
                        <asp:LinkButton ID="lnkPassportView" runat="server" OnClick="lnkPassportView_Click">Click here</asp:LinkButton>
                        &nbsp;<asp:Label ID="lblimgmsg" runat="server" Visible="False"></asp:Label>
                        &nbsp;<br />
                        <div style="overflow: scroll; width: 90%; height: 300px;" runat="server" id="dvPImg"
                            visible="false">
                            &nbsp;<asp:LinkButton ID="lnkPassportView0" runat="server" OnClick="lnkPassportView0_Click">Close view</asp:LinkButton>
                            <img alt="" runat="server" id="imgView" border="0" visible="false" />
                        </div>
                        <br />
                        <asp:LinkButton ID="lnkUploadNew" Visible="false" runat="server" OnClick="lnkUploadNew_Click">Change Passport Copy</asp:LinkButton>
                    </td>
                </tr>
                <tr align="left" valign="top" class="td_Subtitle">
                    <td align="left" valign="top" class="td_Subtitle">
                        Type Of Firm
                    </td>
                    <td align="left" valign="top" class="td_Subtitle">
                        :
                    </td>
                    <td align="left" colspan="3" class="td_Subtitle">
                        <asp:DropDownList ID="ddlFirmType" CssClass="DropWondStyleMast" runat="server" TabIndex="6">
                            <asp:ListItem Text="Select Type" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:Label ID="Label5" runat="server" Text="*" ForeColor="Red"></asp:Label>
                    </td>
                </tr>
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
                <tr align="left" valign="top" class="td_Subtitle">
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
                </tr>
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
            <table width="90%">
                <tr align="center">
                    <td>
                        <asp:Panel ID="PanelAdvocateAcc" Style="border: 3; border-color: Black" runat="server"
                            CssClass="POPopup" Visible="true" Height="400px" DefaultButton="lnkProcess" BorderColor="Black"
                            BorderStyle="Solid" BorderWidth="1pt">
                            <%-- OnPreRender="PanelAdvocateAcc_PreRender"--%>
                            <table>
                                <tr>
                                    <td colspan="1" align="center" class="td_Subtitle">
                                        Browse to Link Accounts Data with Legal Data
                                    </td>
                                    <td align="right">
                                        <asp:ImageButton ID="ImageButton1" runat="server" CssClass="button" OnClick="btnCancel_Click"
                                            ToolTip="Cancel" Text="Cancel" ImageUrl="~/Images/close.png" Height="20px" Width="20px" />
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left" valign="top" class="td_Subtitle">
                                        Search By Name:<asp:TextBox ID="txtSearch" runat="server" CssClass="Text" Text=""
                                            ToolTip="Search" AutoComplete="Off" Height="12px"></asp:TextBox>
                                        <asp:LinkButton ID="lnkProcess" runat="server" ToolTip="Search" CssClass="txthypper"
                                            ForeColor="Blue" OnClick="lnkProcess_Click">Search</asp:LinkButton><%--onprerender="lnkProcess_PreRender"--%>
                                    </td>
                                    <td align="right">
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2" align="left">
                                        <div style="height: 350px; overflow: auto; width: 750px; border-style: solid; border-color: White"
                                            class="divcss">
                                            <asp:Label ID="lblRec" CssClass="td_Subtitle" ForeColor="Red" runat="server" Text="This is Top 10 Records"></asp:Label>
                                            <asp:GridView ID="gvGlData" Width="100%" CssClass="GridStyle" Font-Size="9pt" runat="server"
                                                AutoGenerateColumns="False">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="GL CODE">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="hyper" runat="server" CssClass="txthypperBlue" OnClick="hyper_click"
                                                                Text='<%# Bind("GL_CODE") %>'></asp:LinkButton>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="PARTY_CODE" HeaderText="PARTY CODE" />
                                                    <asp:BoundField DataField="SUB_CODE" HeaderText="SUB CODE" />
                                                    <asp:BoundField DataField="NAME" HeaderText="NAME" />
                                                    <asp:BoundField DataField="CERT_NAME" HeaderText="CERTIFICATE NAME" />
                                                    <asp:BoundField DataField="PHONE" HeaderText="PHONE" />
                                                    <asp:TemplateField Visible="false" HeaderText="PREMESIS">
                                                        <ItemTemplate>
                                                            <asp:Label ID="PREMESIS" runat="server" Text='<%# Bind("PREMESIS") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField Visible="false" HeaderText="POST BOX NO">
                                                        <ItemTemplate>
                                                            <asp:Label ID="POSTBOX_NO" runat="server" Text='<%# Bind("POSTBOX_NO") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField Visible="false" HeaderText="ROAD NAME">
                                                        <ItemTemplate>
                                                            <asp:Label ID="ROAD_NAME" runat="server" Text='<%# Bind("ROAD_NAME") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField Visible="false" HeaderText="PLACE/LANDMARK">
                                                        <ItemTemplate>
                                                            <asp:Label ID="PLACE_LANDMARK" runat="server" Text='<%# Bind("PLACE_LANDMARK") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField Visible="false" HeaderText="CITY/VILLAGE">
                                                        <ItemTemplate>
                                                            <asp:Label ID="CITY_VILLAGE" runat="server" Text='<%# Bind("CITY_VILLAGE") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField Visible="false" HeaderText="TALUKA">
                                                        <ItemTemplate>
                                                            <asp:Label ID="TALUK" runat="server" Text='<%# Bind("TALUK") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField Visible="false" HeaderText="DISTRICT">
                                                        <ItemTemplate>
                                                            <asp:Label ID="DISTRICT" runat="server" Text='<%# Bind("DISTRICT") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField Visible="false" HeaderText="STATE">
                                                        <ItemTemplate>
                                                            <asp:Label ID="STATE" runat="server" Text='<%# Bind("STATE") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField Visible="false" HeaderText="PINCODE">
                                                        <ItemTemplate>
                                                            <asp:Label ID="PINCODE" runat="server" Text='<%# Bind("PINCODE") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField Visible="false" HeaderText="CST">
                                                        <ItemTemplate>
                                                            <asp:Label ID="CST" runat="server" Text='<%# Bind("CST") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField Visible="false" HeaderText="ST">
                                                        <ItemTemplate>
                                                            <asp:Label ID="ST" runat="server" Text='<%# Bind("ST") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="CONTACT">
                                                        <ItemTemplate>
                                                            <asp:Label ID="CONTACT" runat="server" Text='<%# Bind("CONTACT") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField Visible="false" HeaderText="ITAX PAN">
                                                        <ItemTemplate>
                                                            <asp:Label ID="ITAX_PAN" runat="server" Text='<%# Bind("ITAX_PAN") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                                <HeaderStyle BackColor="#787878" ForeColor="White" />
                                            </asp:GridView>
                                        </div>
                                        <%--</ContentTemplate>
                                            </asp:UpdatePanel>--%>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="ddlState" />
            <asp:PostBackTrigger ControlID="ddlDistrict" />
            <asp:PostBackTrigger ControlID="ddlTaluka" />
            <asp:PostBackTrigger ControlID="ddlVillage" />
            <asp:PostBackTrigger ControlID="ddlAdvocateType" />
            <asp:PostBackTrigger ControlID="ddlConstitution" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <script src="../../j/FieldValidations.js" type="text/javascript"></script>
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
