<%--<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/AkshPatal.Master" AutoEventWireup="true"
    CodeBehind="SubAdvocateLink.aspx.cs" Inherits="AkshPatal.Master.Legal.SubAdvocateLink" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <script type="text/javascript" language="javascript">

        function GetLookupDtlLD() {
            var myArgs1 = new Array();
            var winSettings = "center:yes;resizable:no;dialogHeight:500px;dialogWidth:920px;";
            var myArgs1 = window.showModalDialog("../CommonSearch/Lkp_Employee.aspx?Code=1", myArgs1, winSettings);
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
    <asp:UpdatePanel ID="upanelSubCatLink" runat="server">
        <ContentTemplate>
            <table width="100%" cellpadding="5" cellspacing="5" class="txt1" style="height: 100%;">
                <%--<tr>
                    <td colspan="3" align="left">
                        <asp:Label ID="lblValidation" runat="server" Text="" ForeColor="Red" CssClass="txt1"></asp:Label>
                        <asp:Label ID="lblNotification" runat="server" Text="" ForeColor="Blue" CssClass="txt1"></asp:Label>
                        <asp:ValidationSummary ID="valsSummarySave" runat="server" ValidationGroup="vgSave"
                            ShowSummary="true" ShowMessageBox="false" CssClass="txt1" ForeColor="Red" />
                    </td>
                </tr>
                <tr>
                    <td class="td_Subtitle" valign="top">
                        <asp:Panel ID="PnlHeader" runat="server" GroupingText="Arbitrator Information">
                            <table width="100%">
                                <tr>
                                    <td align="left" width="15%" class="td_Subtitle" valign="top">
                                        <asp:Label ID="lblcode" runat="server" Text="Arbitrator : "></asp:Label>
                                    </td>
                                    <td class="td_Subtitle" valign="top">
                                        <asp:TextBox AutoPostBack="true" ID="txtArbitratorCode" runat="server" CssClass="Text"
                                            OnTextChanged="txtArbitratorCode_TextChanged" />
                                        &nbsp;
                                        <asp:LinkButton ID="lnkLookup" runat="server" OnClientClick="javascript:GetLookupDtlLD();"
                                            CausesValidation="False">Select</asp:LinkButton>
                                        <asp:HiddenField ID="hdn_ArbSeq" runat="server" />
                                    </td>
                                    <td>
                                    </td>
                                    <td colspan="2">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                    </td>
                                    <td class="td_Subtitle" valign="top">
                                        <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" />
                                    </td>
                                </tr>
                            </table>
                            <%--<asp:HiddenField ID="hdnResourceType" runat="server" />
                        </asp:Panel>
                    </td>
                </tr>
                <tr>
                    <td class="td_Subtitle" valign="top">
                        <asp:Panel ID="pnlArbitratorDetails" runat="server" Visible="false" GroupingText="Arbitrator Information">
                            <table width="100%">
                                <tr>
                                    <td align="right" class="td_Subtitle" valign="top" width="15%">
                                        <asp:Label ID="lblArbName" runat="server" Text="Arbitrator Name : "></asp:Label>
                                    </td>
                                    <td class="td_Subtitle" valign="top">
                                        <asp:Label ID="lblArbitratorName" runat="server"></asp:Label>
                                    </td>
                                    <td align="right" class="td_Subtitle" valign="top">
                                    </td>
                                    <td class="td_Subtitle" valign="top">
                                    </td>
                                    <td align="right" class="td_Subtitle" valign="top">
                                    </td>
                                    <td class="td_Subtitle" valign="top">
                                    </td>
                                    <td>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="right" class="td_Subtitle" valign="top">
                                        <asp:Label ID="Label1" runat="server" Text="PAN No : "></asp:Label>
                                    </td>
                                    <td class="td_Subtitle" valign="top">
                                        <asp:Label ID="lblPanNo" runat="server"></asp:Label>
                                    </td>
                                    <td align="right" class="td_Subtitle" valign="top">
                                    </td>
                                    <td class="td_Subtitle" valign="top">
                                    </td>
                                    <td align="right" class="td_Subtitle" valign="top">
                                    </td>
                                    <td class="td_Subtitle" valign="top">
                                    </td>
                                    <td>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="right" class="td_Subtitle" valign="top">
                                        <asp:Label ID="lblGL" runat="server" Text="GL Code : "></asp:Label>
                                    </td>
                                    <td class="td_Subtitle" valign="top">
                                        <asp:Label ID="lblGLCode" runat="server"></asp:Label>
                                    </td>
                                    <td align="right" class="td_Subtitle" valign="top">
                                    </td>
                                    <td class="td_Subtitle" valign="top">
                                    </td>
                                    <td>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="right" class="td_Subtitle" valign="top">
                                        <asp:Label ID="lblSubGL" runat="server" Text=" Sub GL Code : "></asp:Label>
                                    </td>
                                    <td class="td_Subtitle" valign="top">
                                        <asp:Label ID="lblSubGLCode" runat="server"></asp:Label>
                                    </td>
                                    <td align="right" class="td_Subtitle" valign="top">
                                    </td>
                                    <td class="td_Subtitle" valign="top">
                                    </td>
                                    <td>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </td>
                </tr>
                <tr>
                    <td class="td_Subtitle" valign="top">
                        <asp:Panel ID="pnlLink" Visible="false" runat="server" GroupingText="Link Sub Advocate to Arbitrator">
                            <table width="100%">
                                <tr valign="bottom">
                                    <td class="td_Subtitle" valign="top">
                                        <asp:CheckBox ID="chkAddSelectAll" Text="Select All" Visible="false" AutoPostBack="true"
                                            OnCheckedChanged="chkAddSelectAll_CheckedChanged" runat="server" />
                                    </td>
                                    <td>
                                    </td>
                                    <td>
                                    </td>
                                    <td colspan="2" class="td_Subtitle" valign="top">
                                        <asp:CheckBox ID="chkRemoveSelectAll" Text="Select All" Visible="false" AutoPostBack="true"
                                            OnCheckedChanged="chkRemoveSelectAll_CheckedChanged" runat="server" />
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2" width="45%" class="td_Subtitle" valign="top">
                                        <asp:Panel ID="panel1" runat="server" ScrollBars="Vertical" Visible="false" Width="100%"
                                            Height="400px">
                                            <asp:GridView ID="gvSubAdvLink" Font-Size="7pt" Font-Names="verdana" AutoGenerateColumns="true"
                                                Width="100%" runat="server">
                                                <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878 "></HeaderStyle>
                                                <Columns>
                                                    <asp:TemplateField ItemStyle-Width="5%" HeaderText="Select">
                                                        <ItemTemplate>
                                                            <asp:CheckBox Height="17px" ID="chkSubAdv" runat="server" />
                                                        </ItemTemplate>
                                                        <ItemStyle />
                                                    </asp:TemplateField>
                                                    <%--<asp:TemplateField ItemStyle-Width="5%" HeaderText="Select">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblSubAdvocateCode" runat="server" Text='<%#Eval("Code") %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <ItemStyle />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField ItemStyle-Width="5%" HeaderText="Select">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblSubAdvocateName" runat="server" Text='<%#Eval("Name") %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <ItemStyle />
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </asp:Panel>
                                    </td>
                                    <td align="center" width="10%" class="td_Subtitle" valign="top">
                                        <asp:Button ID="btnAddSubAdv" runat="server" BorderStyle="Solid" Visible="false"
                                            BorderWidth="1px" Text="ADD >>" Height="25px" Width="129px" OnClick="btnAddSubAdv_Click" />
                                        <br />
                                        <br />
                                        <asp:Button ID="btnRemoveSubAdv" runat="server" BorderStyle="Solid" Visible="false"
                                            BorderWidth="1px" Height="25px" Width="129px" Text="<< Remove" OnClick="btnRemoveSubAdv_Click" />
                                    </td>
                                    <td colspan="2" valign="top" width="45%" class="td_Subtitle">
                                        <asp:Panel ID="panel2" runat="server" ScrollBars="Vertical" Visible="false" Width="100%"
                                            Height="400px">
                                            <asp:GridView ID="gvSubAdvLinkSave" Font-Size="7pt" Font-Names="verdana" AutoGenerateColumns="false"
                                                Width="100%" runat="server">
                                                <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878 "></HeaderStyle>
                                                <Columns>
                                                    <asp:TemplateField ItemStyle-Width="5%" HeaderText="Select">
                                                        <ItemTemplate>
                                                            <asp:CheckBox ID="chkSubAdvLink" runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField ItemStyle-Width="5%" HeaderText="ID" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="SubAdvLinkID" runat="server" Text='<%#Eval("SubAdvLinkID") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <%--<asp:BoundField ItemStyle-Width="15%" DataField="SubAdvLinkID" HeaderText="ID" />
                                                    <asp:BoundField DataField="SubAdvocateCode" ItemStyle-Width="15%" HeaderText="Advocate Code" />
                                                    <asp:BoundField DataField="SubAdvocateName" ItemStyle-Width="20%" HeaderText="Advocate Name" />
                                                    <asp:BoundField DataField="ActiveFrom" ItemStyle-Width="15%" Visible="false" HeaderText="ActiveFrom" />
                                                    <asp:BoundField DataField="ActiveTill" ItemStyle-Width="15%" Visible="false" HeaderText="ActiveTill" />
                                                    <asp:BoundField DataField="ActiveFlag" ItemStyle-Width="15%" Visible="false" HeaderText="ActiveFlag" />
                                                </Columns>
                                            </asp:GridView>
                                        </asp:Panel>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
--%>