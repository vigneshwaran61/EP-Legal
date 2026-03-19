<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/AkshPatal.Master" AutoEventWireup="true"
    CodeBehind="NewCaseStageBulkCreation.aspx.cs" Inherits="AkshPatal.Transaction.CaseTracking.NewCaseStageBulkCreation" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <script language="javascript" type="text/javascript">
        function GetLookupDtlUP() {
            var myArgs1 = new Array();
            var winSettings = "dialogLeft:380px ;dialogTop:160px;center:yes;resizable:no;dialogHeight:500px;dialogWidth:920px";
            var myArgs1 = window.showModalDialog("../../Master/CommonSearch/Lkp_Employee.aspx?Code=2", myArgs1, winSettings);
            if (myArgs1 == null) {
            }
            else {
                document.getElementById('ContentPlaceHolder1_txtArbitratorName').value = myArgs1[1];
                document.getElementById('ContentPlaceHolder1_hdnAbrSeq').value = myArgs1[0];
            }
        }
        function GetLookupDtlLD() {
            var myArgs1 = new Array();
            var winSettings = "dialogLeft:380px ;dialogTop:160px;center:yes;resizable:no;dialogHeight:500px;dialogWidth:920px";
            var myArgs1 = window.showModalDialog("../../Master/CommonSearch/Lkp_Employee.aspx?Code=2", myArgs1, winSettings);
            if (myArgs1 == null) {
            }
            else {
                document.getElementById('ContentPlaceHolder1_txtArbitratorCode').value = myArgs1[1];
                document.getElementById('ContentPlaceHolder1_hdn_ArbSeq').value = myArgs1[0];
            }
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <fieldset id="fsRequestFor" runat="server" class="Fieldset" style="width: 100%;">
        <legend>
            <asp:Label ID="Label12" runat="server" CssClass="td_Subtitle" Text="CaseStage Creation">
            </asp:Label>
        </legend>
        <table width="100%">
            <tr>
                <td align="left">
                    <asp:RadioButtonList ID="rdbCaseStageSelection" runat="server" RepeatDirection="Horizontal"
                        CssClass="td_Subtitle" AutoPostBack="true" OnSelectedIndexChanged="rdbCaseStageSelection_SelectedIndexChanged">
                        <asp:ListItem Value="DL">CaseStage DownLoad</asp:ListItem>
                        <asp:ListItem Value="UP">CaseStage Creation</asp:ListItem>
                    </asp:RadioButtonList>
                </td>
            </tr>
        </table>
    </fieldset>
    <asp:Panel ID="PnlCaseStageDownload" runat="server" Visible="false" Width="100%">
        <fieldset id="fldCaseStageDownload" runat="server" class="Fieldset" style="width: 100%;">
            <legend>
                <asp:Label ID="Label11" runat="server" CssClass="td_Subtitle" Text="CaseStage Download"></asp:Label></legend>
            <table align="center" class="defaultStyle" style="border: 1px solid #787878" width="100%">
                <tr valign="top">
                    <td align="right">
                        <asp:Label ID="lblAdv" runat="server" CssClass="td_Subtitle" Text="Arbitrator : "></asp:Label><span
                            style="color: Red">*</span> &nbsp;&nbsp;
                    </td>
                    <td class="td_Subtitle">
                        <asp:TextBox AutoPostBack="false" ID="txtArbitratorCode" runat="server" CssClass="Text" />
                        &nbsp;
                        <asp:LinkButton ID="lnkLookup" runat="server" OnClientClick="javascript:GetLookupDtlLD();"
                            CausesValidation="False">Select</asp:LinkButton>
                        <asp:HiddenField ID="hdn_ArbSeq" runat="server" />
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <br />
                    </td>
                </tr>
                <tr valign="top">
                    <td>
                    </td>
                    <td>
                        <asp:Button ID="btnDownload" runat="server" CssClass="button" Text="Download" Width="100px"
                            OnClientClick="ClearMsg();" OnClick="btnDownload_Click" />
                    </td>
                </tr>
            </table>
        </fieldset>
    </asp:Panel>
    <asp:Panel runat="server" ID="PnlCaseStageUpload" Visible="false">
        <fieldset id="fldCaseStageUpload" runat="server" class="Fieldset" style="width: 100%;">
            <legend>
                <asp:Label ID="Label1" runat="server" CssClass="td_Subtitle" Text="CaseStage Upload"></asp:Label></legend>
            <table width="100%">
                <tr valign="top">
                    <td>
                        <asp:Label ID="Label2" runat="server" CssClass="td_Subtitle" Text="Arbitrator"></asp:Label>
                    </td>
                    <td>
                        :
                    </td>
                    <td class="td_Subtitle">
                        <asp:TextBox ID="txtArbitratorName" runat="server" CssClass="Text" />
                        &nbsp;
                        <asp:LinkButton ID="LinkButton1" runat="server" OnClientClick="javascript:GetLookupDtlUP();"
                            CausesValidation="False">Select</asp:LinkButton>
                        <asp:HiddenField ID="hdnAbrSeq" runat="server" />
                    </td>
                </tr>
                <tr valign="top" style="display: none">
                    <td>
                        <asp:Label ID="Label3" runat="server" CssClass="td_Subtitle" Text="Case Stage User Code"></asp:Label>
                    </td>
                    <td>
                        :
                    </td>
                    <td class="td_Subtitle">
                        <asp:TextBox ID="txtUserCode" Width="150px" runat="server" CssClass="Text" />
                    </td>
                </tr>
                <tr valign="top" id="trUpload" runat="server">
                    <td align="left" class="td_Subtitle">
                        Upload CaseStage File
                    </td>
                    <td align="left">
                        :
                    </td>
                    <td>
                        <asp:FileUpload ID="FUpOption" runat="server" onchange="ClearMsg()" />
                        &nbsp;<asp:Button ID="btnUpload" runat="server" CssClass="button" OnClientClick="ClearMsg();"
                            Text="Upload" Width="100px" OnClick="btnUpload_Click" />
                    </td>
                </tr>
                <tr valign="top">
                    <asp:Label Visible="false" ID="lblCaseStage" CssClass="Text" runat="server"></asp:Label>
                    <td align="left" class="td_Subtitle" style="width: 20%">
                        Remark
                    </td>
                    <td align="left" style="width: 1%">
                        :
                    </td>
                    <td align="left">
                        <asp:TextBox ID="txtProceedingRemark" runat="server" TextMode="MultiLine" Height="80px"
                            Width="300px" CssClass="Text" Style="resize: none"></asp:TextBox>
                        <span style="color: Red">*</span>
                    </td>
                </tr>
            </table>
            <table width="100%">
                <tr>
                    <td style="width: 48%">
                        <asp:Panel runat="server" ID="pnlException" CssClass="Pannel">
                            <asp:GridView Font-Bold="false" ID="gvException" Width="90%" runat="server" AutoGenerateColumns="False"
                                CssClass="GridStyle" Font-Size="7pt" EmptyDataText="No Exception Contracts">
                                <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878" />
                                <Columns>
                                    <asp:BoundField DataField="contract" HeaderText="Contract No" />
                                    <asp:BoundField DataField="casetransactionno" HeaderText="Case Transaction No" />
                                    <%--<asp:BoundField DataField="usercode" HeaderText="User Code" />--%>
                                    <asp:BoundField DataField="Reason" HeaderText="Reason To Fail" />
                                </Columns>
                            </asp:GridView>
                        </asp:Panel>
                    </td>
                    <td style="width: 2%">
                    </td>
                    <td style="width: 48%">
                        <asp:Panel runat="server" ID="pnlSuccess" CssClass="Pannel">
                            <asp:GridView Font-Bold="false" ID="gvSuccess" Width="90%" runat="server" AutoGenerateColumns="false"
                                CssClass="GridStyle" Font-Size="7pt" EmptyDataText="No Legal Contracts">
                                <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878" />
                                <Columns>
                                    <asp:BoundField DataField="contract" HeaderText="Contract No" />
                                    <asp:BoundField DataField="casetransactionno" HeaderText="Case Transaction No" />
                                    <%--<asp:BoundField DataField="usercode" HeaderText="User Code" />--%>
                                </Columns>
                            </asp:GridView>
                        </asp:Panel>
                    </td>
                </tr>
            </table>
            <table width="100%" id="tblCaseStageDtl" runat="server" visible="false">
                <tr>
                    <td>
                        <br />
                    </td>
                </tr>
                <tr valign="top">
                    <td align="left" class="td_Subtitle" style="width: 20%">
                        Current Case Stage
                    </td>
                    <td align="left" style="width: 1%">
                        :
                    </td>
                    <td align="left">
                        <asp:DropDownList ID="ddlhuCotcasstg" Width="155px" runat="server" AutoPostBack="true"
                            AppendDataBoundItems="true" CssClass="DropWondStyle" OnSelectedIndexChanged="ddlhuCotcasstg_SelectedIndexChanged">
                            <asp:ListItem Text="Please select" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                        <span style="color: Red">*</span>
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
                        <span style="color: Red">*</span>
                    </td>
                </tr>
                <tr>
                    <td>
                    </td>
                    <td>
                    </td>
                    <td>
                        <asp:Button ID="btnAdd" runat="server" Text="Add Case Stage" CssClass="button" Width="110px"
                            OnClick="btnAdd_Click" />
                    </td>
                </tr>
                <tr>
                    <td colspan="4">
                        <asp:UpdatePanel ID="UpnlAdd" runat="server">
                            <ContentTemplate>
                                <asp:GridView ID="gvAdd" runat="server" AutoGenerateColumns="false" Font-Bold="false"
                                    CssClass="GridStyle" Font-Size="8pt" Width="90%">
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
        </fieldset>
    </asp:Panel>
</asp:Content>
