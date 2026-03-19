<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/AkshPatal.Master" AutoEventWireup="true"
    CodeBehind="LANewCaseStageEntry.aspx.cs" Inherits="AkshPatal.Transaction.CaseTracking.LANewCaseStageEntry" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:Panel ID="pHeader" runat="server" CssClass="Pannel" GroupingText="Case Details">
        <table width="100%">
            <tr runat="server" id="tr_JruBranch" visible="false">
                <td width="5px">
                </td>
                <td valign="top" align="left" class="td_Subtitle" width="20%">
                    Jurisdiction Branch
                </td>
                <td valign="top" align="left" width="5px">
                    :
                </td>
                <td valign="top">
                    <asp:DropDownList ID="ddlhuJuridic_Branch" TabIndex="1" runat="server" Width="130px"
                        AutoPostBack="true" AppendDataBoundItems="true" CssClass="DropWondStyle" OnSelectedIndexChanged="ddlhuJuridic_Branch_SelectedIndexChanged">
                        <asp:ListItem Value="0" Text="--Select--"></asp:ListItem>
                    </asp:DropDownList>
                </td>
                <td valign="top" align="left" class="td_Subtitle" width="20%">
                </td>
                <td valign="top" align="left" width="5px">
                </td>
                <td valign="top">
                </td>
            </tr>
            <tr valign="top">
                <td>
                    <%-- <asp:CheckBox ID="chkSearch" runat="server"  AutoPostBack="true"
                                    oncheckedchanged="chkSearch_CheckedChanged" />--%>
                </td>
                <td valign="top" align="left" class="td_Subtitle" width="20%">
                    Contract No
                </td>
                <td valign="top" align="left" width="5px">
                    :
                </td>
                <td valign="top">
                    <asp:TextBox ID="txtSearch" Enabled="true" runat="server" CssClass="Text" AutoPostBack="true"
                        AutoComplete="Off" OnTextChanged="txtSearch_TextChanged"></asp:TextBox>
                </td>
                <td valign="top" align="left" class="td_Subtitle" width="20%">
                </td>
                <td valign="top" align="left" width="5px">
                </td>
                <td valign="top">
                </td>
            </tr>
            <tr valign="top" id="TRtransactioSeq" runat="server" visible="false">
                <td>
                </td>
                <td valign="top" align="left" class="td_Subtitle" width="20%">
                    Case No
                </td>
                <td valign="top" align="left" width="5px">
                    :
                </td>
                <td valign="top" align="left" class="td_Subtitle" width="20%">
                    <asp:DropDownList ID="ddlCaseTraansactionSeq" TabIndex="1" runat="server" Width="130px"
                        AppendDataBoundItems="true" CssClass="DropWondStyle">
                        <asp:ListItem Value="0">Please Select</asp:ListItem>
                    </asp:DropDownList>
                </td>
                <td valign="top" align="left" width="5px">
                    <asp:Button ID="btnhusearch" runat="server" Visible="false" Text="Search" CssClass="button"
                        OnClick="btnhusearch_Click" />
                </td>
                <td valign="top" align="left" class="td_Subtitle" width="20%">
                </td>
                <td valign="top" align="left" width="5px">
                </td>
                <td valign="top">
                </td>
            </tr>
            <%--<tr>
                <td>
                </td>
                <td valign="top" align="left" class="td_Subtitle">
                    From Date
                </td>
                <td valign="top" align="left">
                    :
                </td>
                <td valign="top" class="td_Subtitle">
                    <asp:TextBox ID="txthufrom" runat="server" Text="DD/MM/YYYY" TabIndex="5" Width="100px"
                        CssClass="Cal_Text"></asp:TextBox>
                    <asp:Image ID="Image1" Width="15px" ImageAlign="AbsMiddle" runat="server" ImageUrl="~/Images/cal.gif" />
                    <ACKT:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txthufrom"
                        PopupButtonID="Image1" Format="dd/MM/yyyy">
                    </ACKT:CalendarExtender>
                </td>
                <td valign="top" align="left" class="td_Subtitle">
                    To Date
                </td>
                <td valign="top" align="left">
                    :
                </td>
                <td valign="top" class="td_Subtitle">
                    <asp:TextBox ID="txthuto" runat="server" Width="100px" Text="DD/MM/YYYY" TabIndex="6"
                        CssClass="Cal_Text"></asp:TextBox>
                    <asp:Image ID="Image2" Width="15px" ImageAlign="AbsMiddle" runat="server" ImageUrl="~/Images/cal.gif" />
                    <ACKT:CalendarExtender ID="CalendarExtender2" runat="server" PopupButtonID="Image2"
                        TargetControlID="txthuto" Format="dd/MM/yyyy">
                    </ACKT:CalendarExtender>
                </td>
            </tr>--%>
            <tr>
                <td colspan="8" align="right">
                </td>
            </tr>
        </table>
    </asp:Panel>
    <asp:Panel ID="pDetail" Visible="false" CssClass="Pannel" runat="server" GroupingText="Case Stage Entry">
        <table id="tdDetails" visible="false" runat="server" width="100%">
            <tr>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                        <ContentTemplate>
                            <asp:GridView ID="gvEdit" runat="server" Font-Bold="false" AutoGenerateColumns="false"
                                Font-Size="9pt" Font-Names="Verdana" Width="90%">
                                <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878" />
                                <Columns>
                                    <asp:TemplateField HeaderText="SrNo">
                                        <ItemTemplate>
                                            <%# Container.DataItemIndex + 1 %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Previous Hearing Date">
                                        <ItemTemplate>
                                            <asp:Label ID="lblPrevHearingDate" runat="server" Text='<%#Eval("Previous_Hearing_Date") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Case Stage Name">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCasestage" runat="server" Text='<%#Eval("CaseStageName") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Sub Case Stage Name">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSubCaseStage" runat="server" Text='<%#Eval("SubCaseStageName") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
        </table>
        <asp:Panel ID="PnlUpContractDetails" CssClass="Pannel" runat="server" Visible="false"
            GroupingText="Contract Details">
            <table id="TBbContractDetails" visible="false" runat="server" width="100%" class="td_Subtitle">
                <tr valign="top" class="td_Subtitle">
                    <td class="style2">
                        <asp:Label ID="Label16" runat="server" Text="Customer Cluster Id"></asp:Label>
                    </td>
                    <td class="style3">
                        :
                    </td>
                    <td class="style4">
                        <asp:Label ID="lblCustomerClusterId" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr valign="top" class="td_Subtitle">
                    <td class="style2">
                        <asp:Label ID="Label22" runat="server" Text="Recall Code"></asp:Label>
                    </td>
                    <td class="style3">
                        :
                    </td>
                    <td class="style4">
                        <asp:Label ID="lblRecallCode" runat="server"></asp:Label>
                    </td>
                    <td class="style5">
                        <asp:Label ID="Label26" runat="server" Text="Recall Date"></asp:Label>
                    </td>
                    <td class="style6">
                        :
                    </td>
                    <td>
                        <asp:Label ID="lblRecallDate" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr valign="top" class="td_Subtitle">
                    <td class="style2">
                        <asp:Label ID="Label24" runat="server" Text="LotSeq No."></asp:Label>
                    </td>
                    <td class="style3">
                        :
                    </td>
                    <td class="style4">
                        <asp:Label ID="lblLotSeqNo" runat="server"></asp:Label>
                    </td>
                    <td class="style2">
                        <asp:Label ID="Label19" runat="server" Text="LotCode"></asp:Label>
                    </td>
                    <td class="style3">
                        :
                    </td>
                    <td class="style4">
                        <asp:Label ID="lblLotCode" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr valign="top" class="td_Subtitle">
                    <td class="style5">
                        <asp:Label ID="Label21" runat="server" Text="Lot Date"></asp:Label>
                    </td>
                    <td class="style6">
                        :
                    </td>
                    <td>
                        <asp:Label ID="lblLotdate" runat="server"></asp:Label>
                    </td>
                    <td class="style5">
                        <asp:Label ID="Label28" runat="server" Text="BatchSeq No."></asp:Label>
                    </td>
                    <td class="style6">
                        :
                    </td>
                    <td>
                        <asp:Label ID="lblBatchSeqNo" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr valign="top" class="td_Subtitle">
                    <td class="style2">
                        <asp:Label ID="Label23" runat="server" Text="Batch Code"></asp:Label>
                    </td>
                    <td class="style3">
                        :
                    </td>
                    <td class="style4">
                        <asp:Label ID="lblBatchCode" runat="server"></asp:Label>
                    </td>
                    <td class="style2">
                        <asp:Label ID="Label25" runat="server" Text="Batch Date"></asp:Label>
                    </td>
                    <td class="style6">
                        :
                    </td>
                    <td>
                        <asp:Label ID="lblBatchDate" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td class="style2">
                        <asp:Label ID="Label29" runat="server" Text="Allocation Header Seq"></asp:Label>
                    </td>
                    <td class="style3">
                        :
                    </td>
                    <td class="style4">
                        <asp:Label ID="lblAllocationHeaderSeq" runat="server"></asp:Label>
                    </td>
                    <td class="style2">
                        <asp:Label ID="Label27" runat="server" Text="Allocation Header Code"></asp:Label>
                    </td>
                    <td class="style3">
                        :
                    </td>
                    <td class="style4">
                        <asp:Label ID="lblAllocationHeaderCode" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr valign="top" class="td_Subtitle">
                    <td class="style2">
                        <asp:Label ID="Label17" runat="server" Text="Allocation Detail Code"></asp:Label>
                    </td>
                    <td class="style3">
                        :
                    </td>
                    <td class="style4">
                        <asp:Label ID="lblAllocationDetailCode" runat="server"></asp:Label>
                    </td>
                    <td class="style2">
                        <asp:Label ID="Label20" runat="server" Text="Allocation Date"></asp:Label>
                    </td>
                    <td class="style3">
                        :
                    </td>
                    <td class="style4">
                        <asp:Label ID="lblAllocationDate" runat="server"></asp:Label>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <table id="tdDateSelection" runat="server" visible="false" width="100%">
            <tr>
                <td valign="top" align="left" class="td_Subtitle">
                    <asp:RadioButtonList ID="rdbDateSelection" runat="server" Font-Bold="False" Font-Italic="False"
                        AutoPostBack="true" OnSelectedIndexChanged="rdbDateSelection_SelectedIndexChanged"
                        RepeatDirection="Horizontal">
                        <asp:ListItem Value="1">Stage Update (No Date)</asp:ListItem>
                        <asp:ListItem Value="2">Stage Update (With Date)</asp:ListItem>
                    </asp:RadioButtonList>
                </td>
            </tr>
        </table>
        <table>
            <tr id="trDate" runat="server" visible="false">
                <td valign="top" align="left" class="td_Subtitle">
                    Previous Hearing Date
                </td>
                <td valign="top" align="left" class="td_Subtitle">
                    :
                </td>
                <td valign="top" align="left" class="td_Subtitle">
                    <asp:TextBox ID="txtPreHearing" Enabled="false" runat="server" Text="DD/MM/YYYY"
                        TabIndex="5" Width="100px" CssClass="Cal_Text"></asp:TextBox>
                    <%--<asp:Image ID="Image1" Width="15px" ImageAlign="AbsMiddle" Visible="false" runat="server"
                        ImageUrl="~/Images/cal.gif" />
                    <ACKT:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtPreHearing"
                        PopupButtonID="Image1" Format="dd/MM/yyyy">
                    </ACKT:CalendarExtender>--%>
                </td>
            </tr>
        </table>
        <table id="tdAddNewEntry" runat="server" visible="false" width="100%">
            <%--<tr valign="top" class="td_Subtitle">
                <td>
                    <asp:Label ID="lblNatureProceeding" runat="server" Text=" Nature Procceding"></asp:Label>
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:DropDownList ID="ddlNatureProceeding" CssClass="DropWondStyleMast" runat="server"
                        AppendDataBoundItems="true" OnSelectedIndexChanged="ddlNatureProceeding_SelectedIndexChanged"
                        AutoPostBack="True" TabIndex="3">
                        <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                    </asp:DropDownList>
                    <span style="color: Red">*</span>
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
                    <asp:DropDownList ID="ddlCaseDescription" CssClass="DropWondStyleMast" runat="server"
                        AutoPostBack="true" AppendDataBoundItems="true" TabIndex="4" OnSelectedIndexChanged="ddlCaseDescription_SelectedIndexChanged">
                        <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                    </asp:DropDownList>
                    <span style="color: red">*</span>
                </td>
            </tr>--%>
            <tr id="trCaseStage" runat="server">
                <td valign="top" align="left" class="td_Subtitle">
                    Current Case Stage
                </td>
                <td valign="top" align="left" width="5px">
                    :
                </td>
                <td valign="top" align="left">
                    <asp:DropDownList ID="ddlhuCotcasstg" Width="155px" runat="server" AutoPostBack="true"
                        AppendDataBoundItems="true" CssClass="DropWondStyle" OnSelectedIndexChanged="ddlhuCotcasstg_SelectedIndexChanged">
                        <asp:ListItem Text="Please select" Value="0"></asp:ListItem>
                    </asp:DropDownList>
                    <%--<asp:Label Visible="false" ID="lblCaseStage" CssClass="Text" runat="server"></asp:Label>--%>
                    <span style="color: Red">*</span>
                </td>
                <td valign="top" align="left" class="td_Subtitle" width="15%">
                </td>
                <td valign="top" align="left" width="5px">
                </td>
                <td valign="top" align="left" colspan="4">
                </td>
            </tr>
            <tr id="trSubCaseStageDDl" runat="server" visible="false">
                <td valign="top" align="left" class="td_Subtitle">
                    Sub Case Stage
                </td>
                <td valign="top" align="left" width="5px">
                    :
                </td>
                <td valign="top" align="left">
                    <asp:DropDownList ID="ddlSubCaseStage" Width="155px" runat="server" AppendDataBoundItems="true"
                        CssClass="DropWondStyle">
                        <asp:ListItem Text="Please select" Value="0"></asp:ListItem>
                    </asp:DropDownList>
                    <%--<asp:Label Visible="false" ID="lblSubCaseStage" CssClass="Text" runat="server"></asp:Label>--%>
                    <span style="color: Red">*</span>
                </td>
                <td valign="top" align="left" class="td_Subtitle" width="15%">
                </td>
                <td valign="top" align="left" width="5px">
                </td>
                <td valign="top" align="left" colspan="4">
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Button ID="btnAdd" runat="server" Text="Add Case Stage" CssClass="button" Width="110px"
                        OnClick="btnAdd_Click" />
                </td>
            </tr>
        </table>
        <table width="100%">
            <tr>
                <td>
                    <asp:UpdatePanel ID="UpnlAdd" runat="server">
                        <ContentTemplate>
                            <%--<asp:GridView ID="gvAddOld" runat="server" AutoGenerateColumns="false" Font-Bold="false"
                                CssClass="GridStyle" Width="90%">
                                <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878" />
                                <Columns>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <table width="90%">
                                                <tr>
                                                    <td align="left" width="5%">
                                                    </td>
                                                    <td align="left" width="10%">
                                                        SrNo
                                                    </td>
                                                    <td align="left" width="30%">
                                                        Case Stage
                                                    </td>
                                                    <td align="left" width="30%">
                                                        Sub Case Stage
                                                    </td>
                                                    <td align="left" width="15%">
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <table width="90%">
                                                <tr>
                                                    <td align="left" width="5%">
                                                    </td>
                                                    <td align="left" width="10%">
                                                        <%# Container.DataItemIndex + 1 %>
                                                    </td>
                                                    <td align="left" width="30%">
                                                        <asp:Label ID="lblCaseStage" runat="server" Text='<%#Eval("CaseStage") %>'></asp:Label>
                                                    </td>
                                                    <td align="left" width="30%">
                                                        <asp:Label ID="lblSubCaseStage" runat="server" Text='<%#Eval("SubCaseStage") %>'></asp:Label>
                                                    </td>
                                                    <td align="left" width="15%">
                                                        <asp:LinkButton ID="lnkRemove" runat="server" OnClick="lnkRemove_Click">Remove</asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>--%>
                            <asp:GridView ID="gvAdd" runat="server" AutoGenerateColumns="false" Font-Bold="false"
                                CssClass="GridStyle" Width="90%">
                                <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878" />
                                <Columns>
                                    <asp:TemplateField HeaderText="SrNo">
                                        <ItemTemplate>
                                            <%# Container.DataItemIndex + 1 %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Case Stage">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCaseStage" runat="server" Text='<%#Eval("CaseStage") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Sub Case Stage">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSubCaseStage" runat="server" Text='<%#Eval("SubCaseStage") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField AccessibleHeaderText="Remove">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkRemove" runat="server" OnClick="lnkRemove_Click">Remove</asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
        </table>
    </asp:Panel>
</asp:Content>
