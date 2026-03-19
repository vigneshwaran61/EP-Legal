<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/AkshPatal.Master" AutoEventWireup="true"
    CodeBehind="AdvocateMaster.aspx.cs" Inherits="AkshPatal.Master.Legal.AdvocateMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <fieldset id="Fieldset1" runat="server" style="border: 1px solid gray; width: 90%;">
                <legend style="border: 2pt" class="Text">
                    <strong>Vendor Search</strong></legend>
                <table width="100%">
                    <tr>
                        <td>
                            <fieldset id="Fieldset3" runat="server" style="border: 1px solid gray; width: 90%;">
                                <legend style="border: 2pt" class="Text">
                                    <strong>Search Vendor</strong></legend>
                                <table class="tbl">
                                    <tr>
                                        <td class="Text" width="100px">Enter Text</td>
                                        <td class="Text" width="1px">:
                                        </td>
                                        <td width="200px">
                                            <asp:TextBox ID="txtSearchVendor" CssClass="txtwidth" runat="server" PlaceHolder="Enter Vendor Code or Name or PAN" Width="200px"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="button" OnClick="btnSearch_Click" Width="100px" />
                                            &nbsp;<asp:Button ID="btnReset" runat="server" CssClass="button" OnClick="btnReset_Click" Text="Reset" Width="100px" />
                                        </td>
                                    </tr>
                                </table>
                            </fieldset>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <label class="Label">
                                Page Size:</label>
                            <asp:DropDownList ID="ddpPageSize" OnSelectedIndexChanged="ddpPageSize_SelectedIndexChanged" AutoPostBack="true" runat="server">
                                <asp:ListItem Text="10" Value="10"></asp:ListItem>
                                <asp:ListItem Text="20" Value="20"></asp:ListItem>
                                <asp:ListItem Text="50" Value="50"></asp:ListItem>
                                <asp:ListItem Text="100" Value="100"></asp:ListItem>
                            </asp:DropDownList>
                            </label>
                            <label style="font-size: 13px; font-family: Verdana;" runat="server" id="Label7">
                                |</label>
                            <label class="Label">
                                Page Number:</label>
                            <label style="font-size: 13px; font-family: Verdana;" runat="server" id="lblPageNo_1">
                            </label>
                            <label style="font-size: 13px; font-family: Verdana;" runat="server" id="Label8">
                                |</label>
                            <label class="Label">
                                Total Record:</label>
                            <label style="font-size: 13px; font-family: Verdana;" runat="server" id="lblTotRec_1">
                            </label>


                            <br />
                            <asp:Repeater ID="rptPager_1" runat="server">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkPage_1" runat="server" Text='<%#Eval("Text") %>' CausesValidation="false"
                                        CommandArgument='<%# Eval("Value") %>' Enabled='<%# Eval("Enabled") %>' Font-Names="verdana"
                                        OnClick="Page_Changed" Font-Size="13px" Font-Bold="true" CssClass="paginationTG"></asp:LinkButton>
                                </ItemTemplate>
                            </asp:Repeater>
                        </td>
                    </tr>
                    <tr>
                        <td>

                            <asp:GridView ID="gdVendorDtl" runat="server" AutoGenerateColumns="False" Width="99%" CellPadding="4" ForeColor="#333333" GridLines="None" OnRowCommand="gdVendorDtl_RowCommand">
                                <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                <Columns>
                                    <asp:TemplateField HeaderText="Sr.No." HeaderStyle-HorizontalAlign="Left">
                                        <ItemTemplate>
                                            <asp:Label ID="gdlbl_Sr" runat="server" CssClass="Text" Text='<%#Eval("RowNumber") %>'></asp:Label>

                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Vendor Code" HeaderStyle-HorizontalAlign="Left">
                                        <ItemTemplate>
                                            <asp:Label ID="gdlbl_PartyCode" runat="server" CssClass="Text" Text='<%#Eval("PARTY_CODE") %>'></asp:Label>
                                            <asp:HiddenField ID="HdnPREMESIS" runat="server" Value='<%#Eval("PREMESIS") %>'></asp:HiddenField>
                                            <asp:HiddenField ID="HdnNAME" runat="server" Value='<%#Eval("NAME") %>'></asp:HiddenField>
                                            <asp:HiddenField ID="HdnPOSTBOX_NO" runat="server" Value='<%#Eval("POSTBOX_NO") %>'></asp:HiddenField>
                                            <asp:HiddenField ID="HdnROAD_NAME" runat="server" Value='<%#Eval("ROAD_NAME") %>'></asp:HiddenField>
                                            <asp:HiddenField ID="HdnPLACE_LANDMARK" runat="server" Value='<%#Eval("PLACE_LANDMARK") %>'></asp:HiddenField>
                                            <asp:HiddenField ID="HdnCITY_VILLAGE" runat="server" Value='<%#Eval("CITY_VILLAGE") %>'></asp:HiddenField>
                                            <asp:HiddenField ID="HdnTALUK" runat="server" Value='<%#Eval("TALUK") %>'></asp:HiddenField>
                                            <asp:HiddenField ID="HdnDISTRICT" runat="server" Value='<%#Eval("DISTRICT") %>'></asp:HiddenField>
                                            <asp:HiddenField ID="HdnSTATE" runat="server" Value='<%#Eval("STATE") %>'></asp:HiddenField>
                                            <asp:HiddenField ID="HdnPINCODE" runat="server" Value='<%#Eval("PINCODE") %>'></asp:HiddenField>
                                            <asp:HiddenField ID="HdnPHONE" runat="server" Value='<%#Eval("PHONE") %>'></asp:HiddenField>
                                            <asp:HiddenField ID="HdnITAX_PAN" runat="server" Value='<%#Eval("ITAX_PAN") %>'></asp:HiddenField>
                                            <asp:HiddenField ID="HdnCST" runat="server" Value='<%#Eval("CST") %>'></asp:HiddenField>
                                            <asp:HiddenField ID="HdnST" runat="server" Value='<%#Eval("ST") %>'></asp:HiddenField>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Vendor Name" HeaderStyle-HorizontalAlign="Left">
                                        <ItemTemplate>
                                            <asp:Label ID="gdlbl_PartyName" runat="server" CssClass="Text" Text='<%#Eval("NAME") %>'></asp:Label>

                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="GL Code" HeaderStyle-HorizontalAlign="Left">
                                        <ItemTemplate>
                                            <asp:Label ID="gdlbl_GlCode" runat="server" CssClass="Text" Text='<%#Eval("GL_CODE") %>'></asp:Label>

                                        </ItemTemplate>
                                    </asp:TemplateField>


                                    <asp:TemplateField HeaderText="Sub GL Code" HeaderStyle-HorizontalAlign="Left">
                                        <ItemTemplate>
                                            <asp:Label ID="gdlbl_SubGLCode" runat="server" CssClass="Text" Text='<%#Eval("SUB_CODE") %>'></asp:Label>

                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Retrieve Advocate Info" HeaderStyle-HorizontalAlign="Left">
                                        <ItemTemplate>

                                            <asp:LinkButton ID="lnkToOfas" runat="server"
                                                CssClass="linkBtn" CommandName="lnk" CommandArgument='<%# Container.DataItemIndex %>'>Retrieve Advocate Info</asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>


                                </Columns>
                                <EditRowStyle BackColor="#999999" />
                                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                <HeaderStyle BackColor="Gray" Font-Bold="True" ForeColor="White" />

                                <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
                                <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                                <SortedAscendingCellStyle BackColor="#E9E7E2" />
                                <SortedAscendingHeaderStyle BackColor="#506C8C" />
                                <SortedDescendingCellStyle BackColor="#FFFDF8" />
                                <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
                            </asp:GridView>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <label class="Label">
                                Page Size:</label>
                            <label style="font-size: 13px; font-family: Verdana;" runat="server" id="PageSize">
                            </label>
                            <label style="font-size: 13px; font-family: Verdana;" runat="server" id="PageSizeDiv">
                                |</label>
                            <label class="Label">
                                Page Number:</label>
                            <label style="font-size: 13px; font-family: Verdana;" runat="server" id="PageNumber">
                            </label>
                            <label style="font-size: 13px; font-family: Verdana;" runat="server" id="Label14">
                                |</label>
                            <label class="Label">
                                Total Record:</label>
                            <label style="font-size: 13px; font-family: Verdana;" runat="server" id="TotalCount">
                            </label>
                            <br />
                            <asp:Repeater ID="rptPager" runat="server">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkPage" runat="server" Text='<%#Eval("Text") %>' CausesValidation="false"
                                        CommandArgument='<%# Eval("Value") %>' Enabled='<%# Eval("Enabled") %>' Font-Names="verdana"
                                        OnClick="Page_Changed" Font-Size="13px" Font-Bold="true" CssClass="paginationTG"></asp:LinkButton>
                                </ItemTemplate>
                            </asp:Repeater>
                        </td>
                    </tr>
                </table>
            </fieldset>

            <fieldset id="Fieldset2" runat="server" style="border: 1px solid gray; width: 90%;">
                <legend style="border: 2pt" class="Text">
                    <strong>Vendor Detail</strong></legend>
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

                    </tr>
                    <tr align="left" valign="top" class="td_Subtitle">
                        <td align="left" valign="top" class="td_Subtitle">Full Name
                        </td>
                        <td align="left" class="td_Subtitle">:
                        </td>
                        <td align="left" class="td_Subtitle">First/Compny<br />
                            <asp:TextBox ID="txtFirstName" CssClass="txtwidth" runat="server" TabIndex="2" MaxLength="50"></asp:TextBox>
                        </td>
                        <td align="left" class="td_Subtitle">Middle<br />
                            <asp:TextBox ID="txtMiddleName" CssClass="txtwidth" runat="server" TabIndex="3" MaxLength="50"></asp:TextBox>
                        </td>
                        <td align="left" class="td_Subtitle">Last<br />
                            <asp:TextBox ID="txtLastName" CssClass="txtwidth" runat="server" TabIndex="4" MaxLength="50"></asp:TextBox>
                        </td>
                    </tr>
                    <%-- <tr align="left" valign="top" class="td_Subtitle">
                        <td>
                            <asp:HiddenField ID="HiddenField1" runat="server" />
                        </td>
                        <td></td>
                        <td align="left" valign="top" class="td_Subtitle" colspan="3" >
                            <asp:LinkButton ID="lnkAdvocateAccount"  runat="server" Visible="true" Text="Link With Account"
                                OnClick="lnkAdvocateAccount_Click" TabIndex="5"></asp:LinkButton>
                            <ACKT:ModalPopupExtender ID="ModalPopupAcc" runat="server" PopupControlID="PanelAdvocateAcc"
                                BackgroundCssClass="modalBackground" Enabled="True"  DropShadow="False" TargetControlID="HiddenField1">
                            </ACKT:ModalPopupExtender>
                        </td>
                    </tr>--%>
                    <tr align="left" valign="top" class="td_Subtitle">
                        <td align="left" valign="top" class="td_Subtitle">Vendor Details
                        </td>
                        <td align="left" class="td_Subtitle">:
                        </td>
                        <td align="left" class="td_Subtitle">GL Code<br />
                            <asp:TextBox ID="txtGLCode" CssClass="txtwidth" runat="server" TabIndex="2" MaxLength="50" Enabled="false"></asp:TextBox>
                        </td>
                        <td align="left" class="td_Subtitle">Vendor Code<br />
                            <asp:TextBox ID="txtPartyCode" CssClass="txtwidth" runat="server" TabIndex="3" MaxLength="50" Enabled="false"></asp:TextBox>
                        </td>
                        <td align="left" class="td_Subtitle">Sub GL Code<br />
                            <asp:TextBox ID="txtSubGLCode" CssClass="txtwidth" runat="server" TabIndex="4" MaxLength="50" Enabled="false"></asp:TextBox>
                        </td>
                    </tr>
                    <tr align="left" valign="top" class="td_Subtitle">
                        <td align="left" valign="top" class="td_Subtitle">Constitution
                        </td>
                        <td align="left" class="td_Subtitle">:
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
                        <td align="left" valign="top" class="td_Subtitle">Contact Person
                        </td>
                        <td align="left" class="td_Subtitle">:
                        </td>
                        <td align="left" colspan="3" class="td_Subtitle">If Company<br />
                            <asp:TextBox ID="txtContactPerson" CssClass="txtwidth" runat="server" TabIndex="7"></asp:TextBox>
                        </td>
                    </tr>
                    <tr align="left" valign="top" class="td_Subtitle">
                        <td></td>
                        <td></td>
                        <td align="left" class="td_Subtitle">PAN No<br />
                            <asp:TextBox ID="txtPanNo" CssClass="txtwidth" runat="server" TabIndex="8" MaxLength="10"></asp:TextBox>
                            <br />
                            <asp:RegularExpressionValidator ID="reg" runat="server" ControlToValidate="txtPanNo"
                                Display="Static" ErrorMessage="Invalid PAN Number" ForeColor="Red" ValidationExpression="[A-Z]{5}\d{4}[A-Z]{1}"
                                ValidationGroup="UAD"></asp:RegularExpressionValidator>
                        </td>
                        <td align="left" class="td_Subtitle">CST No<br />
                            <asp:TextBox ID="txtCstNo" CssClass="txtwidth" runat="server" TabIndex="9" MaxLength="50"></asp:TextBox>
                        </td>
                        <td align="left" class="td_Subtitle">ST No<br />
                            <asp:TextBox ID="txtStNo" CssClass="txtwidth" runat="server" TabIndex="10" MaxLength="50"></asp:TextBox>
                        </td>
                    </tr>
                    <tr align="left" valign="top" class="td_Subtitle">
                        <td align="left" valign="top" class="td_Subtitle">Address
                        </td>
                        <td align="left" valign="top" class="td_Subtitle">:
                        </td>
                        <td align="left" valign="top" class="td_Subtitle">Road Name<br />
                            <asp:TextBox ID="txtRoadName" CssClass="txtwidth" runat="server" TabIndex="11" MaxLength="200"></asp:TextBox>
                        </td>
                        <td align="left" valign="top" class="td_Subtitle">Premises<br />
                            <asp:TextBox ID="txtPremises" CssClass="txtwidth" runat="server" TabIndex="12" MaxLength="100"></asp:TextBox>
                        </td>
                        <td align="left" valign="top" class="td_Subtitle">LandMark<br />
                            <asp:TextBox ID="txtLandMark" CssClass="txtwidth" runat="server" TabIndex="13" MaxLength="100"></asp:TextBox>
                        </td>
                        <td align="left" valign="top" class="td_Subtitle">Post Office Name<br />
                            <asp:TextBox ID="txtPostOfficeName" CssClass="txtwidth" runat="server" TabIndex="14" MaxLength="50"></asp:TextBox>
                        </td>
                        <td align="left" valign="top" class="td_Subtitle">PinCode<br />
                            <asp:TextBox ID="txtPinCode" CssClass="txtwidth" runat="server" TabIndex="15" MaxLength="50"></asp:TextBox>
                        </td>
                    </tr>
                    <tr align="left" valign="top" class="td_Subtitle">
                        <td></td>
                        <td></td>
                        <td align="left" valign="top" class="td_Subtitle">State<asp:Label ID="Label3" runat="server" Text="*" ForeColor="Red"></asp:Label><br />
                            <asp:DropDownList ID="ddlState" CssClass="DropWondStyleMast" runat="server" OnSelectedIndexChanged="ddlState_SelectedIndexChanged"
                                AutoPostBack="True" TabIndex="16">
                                <asp:ListItem Text="Please Select" Value="0"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td align="left" valign="top" class="td_Subtitle">District<br />
                            <asp:DropDownList ID="ddlDistrict" CssClass="DropWondStyleMast" runat="server" OnSelectedIndexChanged="ddlDistrict_SelectedIndexChanged"
                                AutoPostBack="True" TabIndex="17">
                                <asp:ListItem Text="Please Select" Value="0"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td align="left" valign="top" class="td_Subtitle">Taluka<br />
                            <asp:DropDownList ID="ddlTaluka" CssClass="DropWondStyleMast" runat="server" OnSelectedIndexChanged="ddlTaluka_SelectedIndexChanged"
                                AutoPostBack="True" TabIndex="18">
                                <asp:ListItem Text="Please Select" Value="0"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td align="left" valign="top" class="td_Subtitle">Village<br />
                            <asp:DropDownList ID="ddlVillage" CssClass="DropWondStyleMast" runat="server" AutoPostBack="True"
                                TabIndex="19">
                                <asp:ListItem Text="Please Select" Value="0"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr align="left" valign="top" class="td_Subtitle">
                        <td align="left" valign="top" class="td_Subtitle">Contact Numbers
                        </td>
                        <td align="left" valign="top" class="td_Subtitle">:
                        </td>
                        <td align="left" valign="top" class="td_Subtitle">Residence Phone No<br />
                            <asp:TextBox ID="txtResidencePhoneNo" CssClass="txtwidth" runat="server" TabIndex="20"
                                MaxLength="15"></asp:TextBox>
                            <br />
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="txtResidencePhoneNo"
                                Display="Static" EnableClientScript="true" ErrorMessage="Invalid Phone No" ForeColor="Red"
                                ValidationExpression="\d+" ValidationGroup="UAD" />
                        </td>
                        <td align="left" valign="top" class="td_Subtitle">Mobile No<br />
                            <asp:TextBox ID="txtMobileNo" CssClass="txtwidth" runat="server" TabIndex="21" MaxLength="12"></asp:TextBox>
                            <br />
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtMobileNo"
                                Display="Static" EnableClientScript="true" ErrorMessage="Invalid Mobile No" ForeColor="Red"
                                ValidationExpression="\d+" ValidationGroup="UAD" />
                        </td>
                        <td align="left" valign="top" class="td_Subtitle">Email ID<br />
                            <asp:TextBox ID="txtEmailId" CssClass="txtwidth" runat="server" TabIndex="21" MaxLength="50"></asp:TextBox>
                            <br />
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ControlToValidate="txtEmailId"
                                Display="Static" EnableClientScript="true" ErrorMessage="Invalid Email" ForeColor="Red"
                                ValidationExpression="^[a-zA-Z0-9+_.-]+@[a-zA-Z0-9.-]+$" ValidationGroup="UAD" />
                        </td>
                    </tr>
                    <tr align="left" valign="top" class="td_Subtitle">
                        <td align="left" valign="top" class="td_Subtitle">Advocate Type
                        </td>
                        <td align="left" valign="top" class="td_Subtitle">:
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
                        <td align="left" class="td_Subtitle">Bar Council No<asp:Label ID="Label9" runat="server" Text="*" ForeColor="Red"></asp:Label>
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
                        <td align="left" valign="top" class="td_Subtitle">Aadhar No<br />
                            <asp:TextBox ID="txtAadharNo" CssClass="txtwidth" runat="server" TabIndex="21" MaxLength="12"
                                onchange="fnValidateAdharNumber(event);" onkeypress="return isNumberKey(event);"
                                onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                        </td>
                    </tr>
                    <tr align="left" valign="top" class="td_Subtitle" runat="server" id="trPassportUpload"
                        visible="false">
                        <td align="left" valign="top" class="td_Subtitle">Passport Copy
                        </td>
                        <td align="left" valign="top" class="td_Subtitle">:
                        </td>
                        <td align="left" colspan="3" class="td_Subtitle">
                            <asp:FileUpload ID="fuPassPort" runat="server" />
                            <asp:Label ID="lblPPImg" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr align="left" valign="top" class="td_Subtitle" runat="server" id="trPassportDownload"
                        visible="false">
                        <td align="left" valign="top" class="td_Subtitle">Click to View Passport Copy
                        </td>
                        <td align="left" valign="top" class="td_Subtitle">:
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
                        <td align="left" valign="top" class="td_Subtitle">Type Of Firm
                        </td>
                        <td align="left" valign="top" class="td_Subtitle">:
                        </td>
                        <td align="left" colspan="3" class="td_Subtitle">
                            <asp:DropDownList ID="ddlFirmType" CssClass="DropWondStyleMast" runat="server" TabIndex="6">
                                <asp:ListItem Text="Select Type" Value="0"></asp:ListItem>
                            </asp:DropDownList>
                            <asp:Label ID="Label5" runat="server" Text="*" ForeColor="Red"></asp:Label>
                        </td>
                    </tr>
                    <%--<tr align="left" valign="top" class="td_Subtitle">
                        <td></td>
                        <td></td>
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
                        <td></td>
                        <td></td>
                        <td colspan="3" align="left" valign="top" class="td_Subtitle">
                            <asp:Label ID="LblMS" runat="server" Visible="false" Text="“ The above advocate will shown to the users for transaction between selected start & end date”"></asp:Label>
                        </td>
                    </tr>
                    <tr align="left" valign="top" class="td_Subtitle">
                        <td align="left" valign="top" class="td_Subtitle">&nbsp;
                        </td>
                        <td align="left" valign="top" class="td_Subtitle">&nbsp;
                        </td>
                        <td align="left" valign="top" class="td_Subtitle">
                            <asp:CheckBox ID="chlDisable" runat="server" TabIndex="27" Visible="False" Text=": Forcefully Disable" />
                        </td>
                    </tr>
                    <%-- <tr valign="top" class="td_Subtitle">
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
                    </tr>--%>
                </table>
            </fieldset>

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
    <asp:HiddenField ID="hdnGLCode" runat="server" />
    <asp:HiddenField ID="hdnSubGLCode" runat="server" />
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
