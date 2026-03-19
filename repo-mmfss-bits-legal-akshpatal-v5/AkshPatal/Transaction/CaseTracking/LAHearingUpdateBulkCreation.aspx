<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/AkshPatal.Master" AutoEventWireup="True"
    CodeBehind="LAHearingUpdateBulkCreation.aspx.cs" Inherits="AkshPatal.Transaction.CaseTracking.LAHearingUpdateBulkCreation" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <script type="text/javascript" language="javascript">

        function GetARBForCreation() {
            var myArgs1 = new Array();
            var winSettings = "dialogLeft:380px ;dialogTop:160px;center:yes;resizable:no;dialogHeight:500px;dialogWidth:920px";
            var myArgs1 = window.showModalDialog("../../Master/CommonSearch/Lkp_Employee.aspx?Code=1", myArgs1, winSettings);
            if (myArgs1 == null) {
            }
            else {
                document.getElementById('ContentPlaceHolder1_txtAdvocate_Creation').value = myArgs1[1];
                document.getElementById('ContentPlaceHolder1_hdn_ArbSeq_Creation').value = myArgs1[0];
                PageMethods.BindAllocHdrSeqforCreation(myArgs1[0]);
            }
        }

        function GetLookupDtlLD() {
            var myArgs1 = new Array();
            var winSettings = "dialogLeft:380px ;dialogTop:160px;center:yes;resizable:no;dialogHeight:500px;dialogWidth:920px";
            var myArgs1 = window.showModalDialog("../../Master/CommonSearch/Lkp_Employee.aspx?Code=1", myArgs1, winSettings);
            if (myArgs1 == null) {
            }
            else {
                document.getElementById('ContentPlaceHolder1_txtAdvocate').value = myArgs1[1];
                document.getElementById('ContentPlaceHolder1_hdn_ArbSeq').value = myArgs1[0];
                PageMethods.BindAllocHdrSeq(myArgs1[0]);
            }
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <fieldset id="fsRequestFor" runat="server" class="Fieldset" style="width: 100%;">
        <legend>
            <asp:Label ID="Label12" runat="server" CssClass="td_Subtitle" Text="Hearing Creation"></asp:Label></legend>
        <table width="100%">
            <tr>
                <td align="left">
                    <asp:RadioButtonList ID="rdbHearingSelection" runat="server" RepeatDirection="Horizontal"
                        CssClass="td_Subtitle" AutoPostBack="true" OnSelectedIndexChanged="rdbHearingSelection_SelectedIndexChanged">
                        <asp:ListItem Value="DL">Hearing DownLoad</asp:ListItem>
                        <asp:ListItem Value="UP">Hearing Creation</asp:ListItem>
                    </asp:RadioButtonList>
                </td>
            </tr>
        </table>
    </fieldset>
    <asp:Panel ID="PnlHearingUpload" Visible="false" CssClass="Pannel" runat="server">
        <fieldset id="Fieldset1" runat="server" class="Fieldset" style="width: 100%;">
            <legend>
                <asp:Label ID="Label1" runat="server" CssClass="td_Subtitle" Text="Hearing Upload"></asp:Label></legend>
            <table width="100%">
                <tr>
                    <td valign="middle" align="left" width="15%">
                        <asp:Label ID="Label19" runat="server" CssClass="td_Subtitle" Text="Select Advocate"></asp:Label>
                    </td>
                    <td valign="top" align="left" width="1%">
                        :
                    </td>
                    <td>
                        <asp:TextBox ID="txtAdvocate_Creation" runat="server" Width="150px" CssClass="Text"
                            AutoPostBack="true" OnTextChanged="txtAdvocate_Creation_TextChanged"></asp:TextBox>
                        <span style="color: Red">*</span>
                        <asp:LinkButton ID="lnkSelectCR" CssClass="Text" OnClientClick="javascript:GetARBForCreation();"
                            Text="Select" runat="server" />
                        <asp:HiddenField ID="hdn_ArbSeq_Creation" runat="server" />
                        <br />
                    </td>
                </tr>
                <tr>
                    <td valign="middle" align="left" width="15%">
                        <asp:Label ID="Label20" runat="server" CssClass="td_Subtitle" Text="Multiple"></asp:Label>
                    </td>
                    <td valign="top" align="left" width="1%">
                        :
                    </td>
                    <td>
                        <asp:RadioButtonList ID="rbtnHearingUpload" runat="server" RepeatDirection="Horizontal"
                            CssClass="td_Subtitle" AutoPostBack="true" OnSelectedIndexChanged="rbtnHearingUpload_SelectedIndexChanged">
                            <%--<asp:ListItem Value="S">Single</asp:ListItem>--%>
                            <asp:ListItem Value="M" Selected="True" Enabled="False">Multiple</asp:ListItem>
                        </asp:RadioButtonList>
                        &nbsp;<br />
                    </td>
                </tr>
                <tr id="TRAllocationNo_CR" runat="server" visible="false">
                    <td valign="middle" align="left" width="15%">
                        <asp:Label ID="Label2" runat="server" CssClass="td_Subtitle" Text="Allocation No"></asp:Label>
                    </td>
                    <td valign="top" align="left" width="1%">
                        :
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlallocationnoCreation" CssClass="DropWondStyle" runat="server"
                            AutoPostBack="True" Width="155px" OnSelectedIndexChanged="ddlallocationnoCreation_SelectedIndexChanged">
                        </asp:DropDownList>
                        <span style="color: Red">*</span> &nbsp;
                        <br />
                    </td>
                </tr>
                <tr id="TRCaseStageGrid" runat="server" visible="false">
                    <td colspan="4">
                        <asp:Panel runat="server" CssClass="Pannel" Visible="false" ID="pGridcasestagedetails"
                            Width="100%" GroupingText="Case Stage Details">
                            <table width="100%">
                                <tr>
                                    <td>
                                        <div id="a" style="width: 100%">
                                        </div>
                                        <div style="width: 60%">
                                            <asp:GridView ID="gvCaseStageDtl" Font-Bold="false" EmptyDataText="No Data Found"
                                                AutoGenerateColumns="false" CssClass="GridStyle" runat="server" Width="100%"
                                                OnRowCommand="gvCaseStageDtl_RowCommand">
                                                <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878 "></HeaderStyle>
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Case Stage Name">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblcasestage" runat="server" Text='<% #Eval("CaseStageName") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Sub Case Stage Name">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblSubcasestage" runat="server" Text='<% #Eval("SubCaseStageName") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <%-- <asp:TemplateField HeaderText="Case Stage" >
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="lnkcasestage" runat="server" Text='<% #Eval("CaseStageseq") %>'
                                                                CommandArgument='<%# DataBinder.Eval(Container, "RowIndex") %>' CommandName="Select" CausesValidation="false"></asp:LinkButton>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>--%>
                                                    <%--<asp:TemplateField HeaderText="File name">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblsubFilename" runat="server" Text='<% #Eval("Filename") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>--%>
                                                    <asp:TemplateField HeaderText="File name">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="lnkselect" runat="server" Text='<% #Eval("Filename") %>' CommandArgument='<% #Eval("FilePath") %>'
                                                                CommandName="Dwonload" CausesValidation="false"></asp:LinkButton>
                                                            <asp:HiddenField ID="hdnhdrseq" runat="server" Value='<% #Eval("CaseStagehdr_seq") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </td>
                </tr>
                <tr>
                    <td colspan="4">
                        <asp:Panel ID="mainpanel" runat="server" Width="90%" Visible="false">
                            <table>
                                <tr>
                                    <td valign="top" align="left" class="td_Subtitle" width="15%">
                                        <asp:Label ID="Label3" runat="server" CssClass="td_Subtitle" Text=" Hearing Code"></asp:Label>
                                    </td>
                                    <td valign="top" align="left" width="1%">
                                        <asp:Label ID="Label4" runat="server" CssClass="td_Subtitle" Text=":"></asp:Label>
                                    </td>
                                    <td valign="top">
                                        <asp:TextBox ID="txtHearingCode" runat="server" MaxLength="50" Width="150px" CssClass="Text"></asp:TextBox>
                                        <span style="color: Red">*</span>
                                    </td>
                                </tr>
                                <tr style="display: none;">
                                    <td valign="top" align="left" class="td_Subtitle">
                                        <asp:Label ID="Label14" runat="server" CssClass="td_Subtitle" Text="Case StageName"></asp:Label>
                                    </td>
                                    <td valign="top" align="left" width="5px">
                                        <asp:Label ID="Label15" runat="server" CssClass="td_Subtitle" Text=":"></asp:Label>
                                    </td>
                                    <td valign="top">
                                        <asp:Label ID="lblcastagename" runat="server" CssClass="td_Subtitle"></asp:Label>
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr id="TRPreviousHearingDate" runat="server" visible="false">
                                    <td valign="top" align="left" class="td_Subtitle" width="15%">
                                        <asp:Label ID="Label16" runat="server" CssClass="td_Subtitle" Text="Previous Hearing Date"></asp:Label>
                                    </td>
                                    <td valign="top" align="left" width="1%">
                                        <asp:Label ID="Label17" runat="server" CssClass="td_Subtitle" Text=":"></asp:Label>
                                    </td>
                                    <td valign="top">
                                        <asp:TextBox ID="txtPreviousHearingDate" Enabled="false" runat="server" MaxLength="50"
                                            Width="150px" CssClass="Text"></asp:TextBox>
                                        <ACKT:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender_txtPreviousHearingDate"
                                            runat="server" TargetControlID="txtPreviousHearingDate" WatermarkText="N/A">
                                        </ACKT:TextBoxWatermarkExtender>
                                        <span style="color: Red">*</span>
                                    </td>
                                </tr>
                                <tr id="TRNextHearingDate" runat="server" visible="false">
                                    <td valign="top" align="left" class="td_Subtitle">
                                        <asp:Label ID="Label5" runat="server" CssClass="td_Subtitle" Text="Next Hearing Date"></asp:Label>
                                    </td>
                                    <td valign="top" align="left" width="5px">
                                        <asp:Label ID="Label6" runat="server" CssClass="td_Subtitle" Text=":"></asp:Label>
                                    </td>
                                    <td valign="top" class="td_Subtitle">
                                        <asp:TextBox ID="txtHearingDate" CssClass="Text" runat="server"></asp:TextBox>
                                        <asp:Image ID="iDateOfFiling" ImageAlign="AbsMiddle" runat="server" ImageUrl="~/Images/cal.gif" />
                                        <ACKT:CalendarExtender ID="ceDateOfFiling" runat="server" Format="dd/MM/yyyy" TargetControlID="txtHearingDate"
                                            PopupButtonID="iDateOfFiling">
                                        </ACKT:CalendarExtender>
                                        <span style="color: Red">*</span>
                                    </td>
                                    <td align="left" width="5px" valign="top">
                                    </td>
                                </tr>
                                <tr>
                                    <asp:Label Visible="false" ID="lblCaseStage" CssClass="Text" runat="server"></asp:Label>
                                    <td valign="top" align="left" class="td_Subtitle" width="15%">
                                        <asp:Label ID="Label7" runat="server" CssClass="td_Subtitle" Text="Proceeding Remark"></asp:Label>
                                    </td>
                                    <td valign="top" align="left" width="5px">
                                        <asp:Label ID="Label8" runat="server" CssClass="td_Subtitle" Text=":"></asp:Label>
                                    </td>
                                    <td valign="top" align="left" colspan="4">
                                        <asp:TextBox ID="txtProceedingRemark" runat="server" TextMode="MultiLine" Height="78px"
                                            Width="272px" CssClass="Text"></asp:TextBox>
                                        <span style="color: Red">*</span>
                                    </td>
                                </tr>
                                <tr valign="top" id="trUpload" runat="server">
                                    <td valign="top" align="left" class="td_Subtitle" width="15%">
                                        <asp:Label ID="Label10" runat="server" CssClass="td_Subtitle" Text="Upload Hearing File"></asp:Label>
                                    </td>
                                    <td valign="top" align="left" width="5px">
                                        <asp:Label ID="Label13" runat="server" CssClass="td_Subtitle" Text=":"></asp:Label>
                                    </td>
                                    <td style="width: 12%">
                                        <asp:FileUpload ID="FUpOption" runat="server" /><%--onchange="ClearMsg()"--%>
                                    </td>
                                    <td style="width: 52%">
                                        <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="~/Documents/HearingUpdate_Template.xlsx"
                                            CssClass="LinkButton">Download sample file</asp:HyperLink>&nbsp;
                                        <asp:LinkButton ID="lnkExContractDwn" Visible="false" runat="server">Download Exception Contract</asp:LinkButton>
                                    </td>
                                </tr>
                                <tr style="display: none;">
                                    <td valign="top" align="center" class="td_Subtitle" width="15%" colspan="5">
                                        <asp:Label ID="lblUploadMessage" runat="server" CssClass="Label" Visible="false"
                                            ForeColor="Blue"></asp:Label>&nbsp;
                                        <asp:Button ID="btnUpload" runat="server" CssClass="button" Text="Upload" Width="100px"
                                            OnClick="btnUpload_Click" /><%--    OnClientClick="ClearMsg();"--%>
                                        <asp:HiddenField ID="hdncasestage" runat="server" />
                                        <asp:HiddenField ID="hdnsubcasestage" runat="server" />
                                        <asp:HiddenField runat="server" ID="hdncasehdrseq" />
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </td>
                </tr>
            </table>
        </fieldset>
    </asp:Panel>
    <asp:Panel ID="PnlHearingDownload" runat="server" Visible="false" Width="100%">
        <fieldset id="fldHearingDownload" runat="server" class="Fieldset" style="width: 100%;">
            <legend>
                <asp:Label ID="Label11" runat="server" CssClass="td_Subtitle" Text="Hearing Download"></asp:Label></legend>
            <table align="center" class="defaultStyle" style="border: 1px solid #787878" width="90%">
                <tr>
                    <td valign="middle" align="left" width="20%">
                        <asp:Label ID="Label22" runat="server" CssClass="td_Subtitle" Text="Select Advocate : "></asp:Label>
                        &nbsp;&nbsp;
                    </td>
                    <td>
                        <asp:TextBox ID="txtAdvocate" runat="server" Width="150px" CssClass="Text" AutoPostBack="true"
                            OnTextChanged="txtAdvocate_TextChanged"></asp:TextBox>
                        <span style="color: Red">*</span>
                        <asp:LinkButton ID="LinkButton1" CssClass="Text" OnClientClick="javascript:GetLookupDtlLD();"
                            Text="Select" runat="server" />
                        <asp:HiddenField ID="hdn_ArbSeq" runat="server" />
                    </td>
                </tr>
                <tr>
                    <td valign="middle" align="left" width="20%">
                        <asp:Label ID="Label18" runat="server" CssClass="td_Subtitle" 
                            Text="Multiple : "></asp:Label>
                        &nbsp;&nbsp;
                    </td>
                    <td>
                        <asp:RadioButtonList ID="rbtnHearingDownLoad" runat="server" RepeatDirection="Horizontal"
                            CssClass="td_Subtitle" AutoPostBack="true" OnSelectedIndexChanged="rbtnHearingDownLoad_SelectedIndexChanged">
                            <%--<asp:ListItem Value="S">Single</asp:ListItem>--%>
                            <asp:ListItem Value="M" Selected="True" Enabled="False">Multiple</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr id="TRAllocationNoDL" runat="server" visible="false">
                    <td valign="middle" align="left" width="20%">
                        <asp:Label ID="Label9" runat="server" CssClass="td_Subtitle" Text="Select Allocation No : "></asp:Label>
                        &nbsp;&nbsp;
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlAllocHdrSeq" CssClass="DropWondStyle" runat="server" AutoPostBack="True"
                            Width="150px">
                            <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                        <span style="color: Red">*</span> &nbsp;
                        <br />
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <br />
                    </td>
                </tr>
                <tr>
                    <td>
                    </td>
                    <td>
                        <asp:Button ID="btnDownload" runat="server" CssClass="button" Text="Download" Width="100px"
                            OnClick="btnDownload_Click" /><%-- OnClientClick="ClearMsg();"--%>
                    </td>
                </tr>
            </table>
        </fieldset>
    </asp:Panel>
</asp:Content>
