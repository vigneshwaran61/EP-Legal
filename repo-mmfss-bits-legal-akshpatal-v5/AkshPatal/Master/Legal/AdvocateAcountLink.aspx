<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/AkshPatal.Master" AutoEventWireup="true" 
    CodeBehind="~/Master/Legal/AdvocateAcountLink.aspx.cs" Inherits="AkshPatal.Master.Legal.AdvocateAcountLink" %>
<%@ MasterType VirtualPath="~/MasterPage/AkshPatal.Master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <style type="text/css">
        .tbl {
            width: 99%;
            margin-top: 10px;
        }

            .tbl td {
                padding: 9px;
                border: 1px outset;
            }

        .linkBtn {
            font-size: 9pt;
            font-family: Verdana;
            color: blue;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <fieldset id="Fieldset2" runat="server" style="border: 1px solid gray; width: 90%;">
                <legend style="border: 2pt" class="Text">
                    <strong>Advocate Detail</strong></legend>
                <table class="tbl" runat="server" id="tblAdvDtl" style="border: 1px solid black;">



                    <tr>
                        <td class="td_Subtitle" width="100px">GL Code
                        </td>
                        <td class="td_Subtitle Text" width="1px">:
                        </td>

                        <td class="td_Subtitle">
                            <asp:Label ID="lblGlCode" runat="server" CssClass="Text" AutoPostBack="True" ViewStateMode="Enabled"
                                Width="100px"></asp:Label>
                        </td>

                        <td class="td_Subtitle" width="110px">Sub GL Code
                        </td>
                        <td class="td_Subtitle Text" width="1px">:
                        </td>
                        <td class="td_Subtitle">
                            <asp:Label ID="lblSubGlCode" runat="server" CssClass="Text" Width="100px" AutoPostBack="True"
                                ViewStateMode="Enabled"></asp:Label>
                        </td>

                        <td class="td_Subtitle" width="100px">Party Code
                        </td>
                        <td class="td_Subtitle Text" width="1px">:
                        </td>
                        <td class="td_Subtitle">
                            <asp:Label ID="lblPartyCode" runat="server" CssClass="Text" Width="100px" AutoPostBack="True"
                                ViewStateMode="Enabled"></asp:Label>
                        </td>
                    </tr>

                    <tr>
                        <td class="td_Subtitle" width="100px">Name
                        </td>
                        <td class="td_Subtitle Text" width="1px">:
                        </td>
                        <td class="td_Subtitle">
                            <asp:Label ID="lblName" runat="server" CssClass="Text" AutoPostBack="True"
                                ViewStateMode="Enabled"></asp:Label>
                        </td>

                        <td class="td_Subtitle" width="110px">Certificate Name
                        </td>
                        <td class="td_Subtitle Text" width="1px">:
                        </td>
                        <td class="td_Subtitle">
                            <asp:Label ID="lblCertificateName" runat="server" CssClass="Text" Width="100px" AutoPostBack="True"
                                ViewStateMode="Enabled"></asp:Label>
                        </td>

                        <td class="td_Subtitle" width="100px">Phone
                        </td>
                        <td class="td_Subtitle Text" width="1px">:
                        </td>
                        <td class="td_Subtitle">
                            <asp:Label ID="lblPhone" runat="server" CssClass="Text" Width="100px" AutoPostBack="True"
                                ViewStateMode="Enabled"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td class="td_Subtitle" width="100px">Premesis
                        </td>
                        <td class="td_Subtitle Text" width="1px">:
                        </td>
                        <td class="td_Subtitle">
                            <asp:Label ID="lblPremises" runat="server" CssClass="Text" Width="100px" AutoPostBack="True"
                                ViewStateMode="Enabled"></asp:Label>
                        </td>

                        <td class="td_Subtitle" width="110px">PostBox No.
                        </td>
                        <td class="td_Subtitle Text" width="1px">:
                        </td>
                        <td class="td_Subtitle">
                            <asp:Label ID="lblPostBoxNo" runat="server" CssClass="Text" Width="100px" AutoPostBack="True"
                                ViewStateMode="Enabled"></asp:Label>
                        </td>

                        <td class="td_Subtitle" width="100px">Road Name
                        </td>
                        <td class="td_Subtitle Text" width="1px">:
                        </td>
                        <td class="td_Subtitle">
                            <asp:Label ID="lblRoadName" runat="server" CssClass="Text" Width="100px" AutoPostBack="True"
                                ViewStateMode="Enabled"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td class="td_Subtitle" width="100px">Place Landmark
                        </td>
                        <td class="td_Subtitle Text" width="1px">:
                        </td>
                        <td class="td_Subtitle">
                            <asp:Label ID="lblPlaceLandMark" runat="server" CssClass="Text" Width="125px" AutoPostBack="True"
                                ViewStateMode="Enabled"></asp:Label>
                        </td>

                        <td class="td_Subtitle" width="110px">City/Village
                        </td>
                        <td class="td_Subtitle Text" width="1px">:
                        </td>
                        <td class="td_Subtitle">
                            <asp:Label ID="lblCITY_VILLAGE" runat="server" CssClass="Text" Width="100px" AutoPostBack="True"
                                ViewStateMode="Enabled"></asp:Label>
                        </td>

                        <td class="td_Subtitle" width="100px">Taluka
                        </td>
                        <td class="td_Subtitle Text" width="1px">:
                        </td>
                        <td class="td_Subtitle">
                            <asp:Label ID="lblTALUK" runat="server" CssClass="Text" Width="100px" AutoPostBack="True"
                                ViewStateMode="Enabled"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td class="td_Subtitle" width="100px">District
                        </td>
                        <td class="td_Subtitle Text" width="1px">:
                        </td>
                        <td class="td_Subtitle">
                            <asp:Label ID="lblDISTRICT" runat="server" CssClass="Text" Width="100px" AutoPostBack="True"
                                ViewStateMode="Enabled"></asp:Label>
                        </td>

                        <td class="td_Subtitle" width="110px">State
                        </td>
                        <td class="td_Subtitle Text" width="1px">:
                        </td>
                        <td class="td_Subtitle">
                            <asp:Label ID="lblSTATE" runat="server" CssClass="Text" Width="100px" AutoPostBack="True"
                                ViewStateMode="Enabled"></asp:Label>
                        </td>

                        <td class="td_Subtitle" width="100px">Pincode
                        </td>
                        <td class="td_Subtitle Text" width="1px">:
                        </td>
                        <td class="td_Subtitle">
                            <asp:Label ID="lblPINCODE" runat="server" CssClass="Text" Width="100px" AutoPostBack="True"
                                ViewStateMode="Enabled"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td class="td_Subtitle" width="100px">CST No.
                        </td>
                        <td class="td_Subtitle Text" width="1px">:
                        </td>
                        <td class="td_Subtitle">
                            <asp:Label ID="lblCST" runat="server" CssClass="Text" Width="100px" AutoPostBack="True"
                                ViewStateMode="Enabled"></asp:Label>
                        </td>

                        <td class="td_Subtitle" width="110px">ST No.
                        </td>
                        <td class="td_Subtitle Text" width="1px">:
                        </td>
                        <td class="td_Subtitle">
                            <asp:Label ID="lblST" runat="server" CssClass="Text" Width="100px" AutoPostBack="True"
                                ViewStateMode="Enabled"></asp:Label>
                        </td>

                        <td class="td_Subtitle" width="100px">Contact Person
                        </td>
                        <td class="td_Subtitle Text" width="1px">:
                        </td>
                        <td class="td_Subtitle">
                            <asp:Label ID="lblCONTACT" runat="server" CssClass="Text" Width="100px" AutoPostBack="True"
                                ViewStateMode="Enabled"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td class="td_Subtitle" width="100px">ITAX PAN No.
                        </td>
                        <td class="td_Subtitle Text" width="1px">:
                        </td>
                        <td class="td_Subtitle">
                            <asp:Label ID="lblITAX_PAN" runat="server" CssClass="Text" Width="100px" AutoPostBack="True"
                                ViewStateMode="Enabled"></asp:Label>
                        </td>

                    </tr>

                </table>
            </fieldset>
            <fieldset id="Fieldset1" runat="server" style="border: 1px solid gray; width: 90%;">
                <legend style="border: 2pt" class="Text">
                    <strong>OFAS Vendor Detail</strong></legend>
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
                                            <asp:TextBox ID="txtSearchVendor" CssClass="txtwidth" runat="server" PlaceHolder="Enter Vendor Code or Name" Width="200px"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="button" OnClick="btnSearch_Click" Width="100px"/>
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
                            <label style="font-size: 13px; font-family: Verdana;" runat="server" id="Label3">
                                |</label>
                            <label class="Label">
                                Page Number:</label>
                            <label style="font-size: 13px; font-family: Verdana;" runat="server" id="lblPageNo_1">
                            </label>
                            <label style="font-size: 13px; font-family: Verdana;" runat="server" id="Label2">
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

                                    <asp:TemplateField HeaderText="Link To Advocate" HeaderStyle-HorizontalAlign="Left">
                                        <ItemTemplate>

                                            <asp:LinkButton ID="lnkToOfas" OnClientClick="return confirm('Are you sure to link this Vendor?')" runat="server"
                                                CssClass="linkBtn" CommandName="lnk" CommandArgument='<%# Container.DataItemIndex %>'>Link To Advocate</asp:LinkButton>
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
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
