<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/AkshPatal.Master" AutoEventWireup="true"
    CodeBehind="NewCaseStageEntry.aspx.cs" Inherits="AkshPatal.Transaction.CaseTracking.NewCaseStageEntry" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <script type="text/javascript">

</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:Panel ID="pHeader" runat="server" Visible="true" CssClass="Pannel" GroupingText="Case Details">
        <table width="100%">
            <tr valign="top">
                <td></td>
                <td valign="top" align="left" class="td_Subtitle" width="20%">Contract No
                </td>
                <td valign="top" align="left" width="5px">:
                </td>
                <td valign="top">
                    <asp:TextBox ID="txtSearch" Enabled="false" runat="server" CssClass="Text" AutoComplete="Off"></asp:TextBox>
                </td>
                <td valign="top" align="left" class="td_Subtitle" width="20%">Case No
                </td>
                <td valign="top" align="left" width="5px">:
                </td>
                <td valign="top">
                    <asp:TextBox ID="txtCaseNo" Enabled="false" runat="server" CssClass="Text" AutoComplete="Off"></asp:TextBox>
                </td>
            </tr>
            <tr valign="top" id="TRtransactioSeq" runat="server" visible="false">
                <td></td>
                <%-- <td valign="top" align="left" class="td_Subtitle" width="20%">
                    Case No
                </td>
                <td valign="top" align="left" width="5px">
                    :
                </td>
                <td valign="top">
                    <asp:TextBox ID="txtCaseNo" Enabled="false" runat="server" CssClass="Text" AutoComplete="Off" ></asp:TextBox>
                </td>--%>
                <td colspan="8" align="right">
                    <asp:Button ID="btnhusearch" runat="server" Visible="false" Text="Search" CssClass="button" />
                </td>
                <td valign="top" align="left" class="td_Subtitle" width="20%"></td>
                <td valign="top" align="left" width="5px"></td>
                <td valign="top"></td>
            </tr>
        </table>
    </asp:Panel>
    <asp:Panel ID="pDetail" Visible="true" CssClass="Pannel" runat="server" GroupingText="Case Stage Entry">
        <asp:GridView ID="gvCaseStage" runat="server" Font-Bold="false" AutoGenerateColumns="false"
            Font-Size="9pt" Font-Names="Verdana" Width="90%" OnRowCommand="gvCaseStage_RowCommand">
            <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878" />
            <RowStyle Wrap="true" />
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
                <asp:TemplateField HeaderText="Case Stage Remarks" ItemStyle-Wrap="true">
                    <ItemTemplate>
                        <asp:Label ID="lblSubCaseStage1" runat="server" Text='<%#Eval("f_Remarks") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Uploaded Files">
                    <ItemTemplate>
                        <asp:LinkButton ID="lbtnaction" runat="server" Enabled='<%# Eval("f_Doc_FileName").ToString() == "" ? false : true %>' CommandArgument='<%# Eval("f_Doc_FileName")  %>' CssClass="LinkButton" CommandName="View"><%# Eval("f_Doc_FileName")  %></asp:LinkButton>
                        <asp:HiddenField ID="DocFilePath" Value='<%#Eval("f_Doc_Filepath") %>' runat="server" />
                         <asp:HiddenField ID="DocDMSID" Value='<%#Eval("f_Doc_DMS_Id") %>' runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
        <br />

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
                <td valign="top" align="left" class="td_Subtitle">Previous Hearing Date
                </td>
                <td valign="top" align="left" class="td_Subtitle">:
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
            <tr id="trCaseStage" runat="server">
                <td valign="top" align="left" class="td_Subtitle">Current Case Stage
                </td>
                <td valign="top" align="left" width="5px">:
                </td>
                <td valign="top" align="left">
                    <asp:DropDownList ID="ddlhuCotcasstg" Width="155px" runat="server" AutoPostBack="true"
                        AppendDataBoundItems="true" CssClass="DropWondStyle" OnSelectedIndexChanged="ddlhuCotcasstg_SelectedIndexChanged">
                        <asp:ListItem Text="Please select" Value="0"></asp:ListItem>
                    </asp:DropDownList>
                    <%--<asp:Label Visible="false" ID="lblCaseStage" CssClass="Text" runat="server"></asp:Label>--%>
                    <span style="color: Red">*</span>
                </td>
                <td valign="top" align="left" class="td_Subtitle" width="15%"></td>
                <td valign="top" align="left" width="5px"></td>
                <td valign="top" align="left" colspan="4"></td>
            </tr>
            <tr runat="server">
                <td valign="top" align="left" class="td_Subtitle">Remark:
                </td>
                <td valign="top" align="left" width="5px">:
                </td>
                <td>
                    <asp:TextBox ID="txtRemark" runat="server" TextMode="MultiLine" Width="310px" Height="75px"> </asp:TextBox>
                    <span style="color: Red">*</span>
                </td>
            </tr>
            <tr id="trSubCaseStageDDl" runat="server" visible="false">
                <td valign="top" align="left" class="td_Subtitle">Sub Case Stage
                </td>
                <td valign="top" align="left" width="5px">:
                </td>
                <td valign="top" align="left">
                    <asp:DropDownList ID="ddlSubCaseStage" Width="155px" runat="server" AppendDataBoundItems="true"
                        CssClass="DropWondStyle">
                        <asp:ListItem Text="Please select" Value="0"></asp:ListItem>
                    </asp:DropDownList>
                    <span style="color: Red">*</span>
                </td>
                <td valign="top" align="left" class="td_Subtitle" width="15%"></td>
                <td valign="top" align="left" width="5px"></td>
                <td valign="top" align="left" colspan="4"></td>
            </tr>
            <tr id="tr1" runat="server">
                <td valign="top" align="left" class="td_Subtitle">Document Type
                </td>
                <td valign="top" align="left" width="5px">:
                </td>
                <td valign="top" align="left">
                    <asp:DropDownList ID="ddlDocType" Width="155px" runat="server" AutoPostBack="true"
                        AppendDataBoundItems="true" CssClass="DropWondStyle" >
                        <asp:ListItem Text="Please select" Value="0"></asp:ListItem>
                    </asp:DropDownList>
                </td>
                <td valign="top" align="left" class="td_Subtitle" width="15%"></td>
                <td valign="top" align="left" width="5px"></td>
                <td valign="top" align="left" colspan="4"></td>
            </tr>
            <tr>
                <td valign="top" align="left" class="td_Subtitle">Upload File
                </td>
                <td valign="top" align="left" width="5px">:
                </td>
                <td valign="top" class="td_Subtitle">
                    <asp:FileUpload ID="fileupload" runat="server"  multiple="multiple" />
                </td>
                <td align="left" width="5px" valign="top"></td>
            </tr>
            <tr>
                <td>
                    <asp:Button ID="btnAdd" runat="server" Text="Add Case Stage" CssClass="button" Width="110px"
                        OnClick="btnAdd_Click" />
                </td>
            </tr>
        </table>

        <asp:UpdatePanel ID="up1" runat="server">
            <ContentTemplate>
                <asp:GridView ID="gvFiles" Font-Bold="false" EmptyDataText="No Data Found" runat="server" AutoGenerateColumns="false"
                    CssClass="GridStyle" Width="90%">
                    <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878 "></HeaderStyle>
                    <Columns>
                        <asp:TemplateField HeaderText="Sr.No">
                            <ItemTemplate>
                                <%#Container.DataItemIndex+1 %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="CaseStage" HeaderText="Case Stage" />
                        <asp:BoundField DataField="CaseStageSeq" HeaderText="Case Stage" Visible="false" />
                        <asp:BoundField DataField="FileName" HeaderText="File Name" />
                        <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkDelete" runat="server" Text="Delete" OnClick="DeleteFile"
                                    CommandArgument='<%# Eval("FileName") %>'></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>

            </ContentTemplate>
        </asp:UpdatePanel>
        <table width="100%">
            <tr>
                <td>
                    <asp:UpdatePanel ID="UpnlAdd" runat="server">
                        <ContentTemplate>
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
                                    <asp:TemplateField HeaderText="Remark">
                                        <ItemTemplate>
                                            <asp:Label ID="lblRemark" runat="server" Text='<%#Eval("Remark") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="File Name">
                                        <ItemTemplate>
                                            <asp:Label runat="server" Text='<%#Eval("FileName") %>'></asp:Label>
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

        <table id="tdDetails" visible="true" runat="server" width="100%">
            <tr>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                        <ContentTemplate>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
        </table>


    </asp:Panel>
</asp:Content>
