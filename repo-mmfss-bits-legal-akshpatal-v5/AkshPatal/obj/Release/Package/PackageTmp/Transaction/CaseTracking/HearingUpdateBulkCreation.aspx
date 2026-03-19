<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/AkshPatal.Master" AutoEventWireup="True"
    CodeBehind="HearingUpdateBulkCreation.aspx.cs" Inherits="AkshPatal.Transaction.CaseTracking.HearingUpdateBulkCreation" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <script type="text/javascript" language="javascript">

        function GetARBForCreation() {
            var myArgs1 = new Array();
            var winSettings = "dialogLeft:380px ;dialogTop:160px;center:yes;resizable:no;dialogHeight:500px;dialogWidth:920px";
            var myArgs1 = window.showModalDialog("../../Master/CommonSearch/Lkp_Employee.aspx?Code=2", myArgs1, winSettings);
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
            var myArgs1 = window.showModalDialog("../../Master/CommonSearch/Lkp_Employee.aspx?Code=2", myArgs1, winSettings);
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
    <asp:Panel ID="PnlHearingUpload" Visible="false" runat="server">
        <fieldset id="Fieldset1" runat="server" class="Fieldset" style="width: 100%;">
            <legend>
                <asp:Label ID="Label1" runat="server" CssClass="td_Subtitle" Text="Hearing Upload"></asp:Label></legend>
            <table width="100%">
                <tr valign="top">
                    <td align="left" style="width: 15%">
                        <asp:Label ID="Label19" runat="server" CssClass="td_Subtitle" Text="Select Arbitrator"></asp:Label>
                    </td>
                    <td valign="top" align="left" style="width: 1%">
                        :
                    </td>
                    <td>
                        <asp:TextBox ID="txtAdvocate_Creation" runat="server" Width="150px" CssClass="Text"></asp:TextBox>
                        <span style="color: Red">*</span>
                        <asp:LinkButton ID="lnkSelectCR" CssClass="Text" OnClientClick="javascript:GetARBForCreation();"
                            Text="Select" runat="server" />
                        <asp:HiddenField ID="hdn_ArbSeq_Creation" runat="server" />
                        <br />
                    </td>
                </tr>
                <%--<tr valign="top">
                    <td colspan="3">
                        <asp:Panel runat="server" Visible="false" ID="mainpanel" Width="90%">
                            <table>--%>
                <tr valign="top">
                    <td align="left" class="td_Subtitle" valign="top" style="width: 20%">
                        <asp:Label ID="Label3" runat="server" CssClass="td_Subtitle" Text=" Hearing Code"></asp:Label>
                    </td>
                    <td align="left" valign="top" style="width: 1%">
                        <asp:Label ID="Label4" runat="server" CssClass="td_Subtitle" Text=":"></asp:Label>
                    </td>
                    <td valign="top">
                        <asp:TextBox ID="txtHearingCode" runat="server" CssClass="Text" MaxLength="50" Width="150px"></asp:TextBox>
                        <span style="color: Red">*</span>
                    </td>
                </tr>
                <tr valign="top">
                    <asp:Label ID="lblCaseStage" runat="server" CssClass="Text" Visible="false"></asp:Label>
                    <td align="left" class="td_Subtitle">
                        <asp:Label ID="Label7" runat="server" CssClass="td_Subtitle" Text="Proceeding Remark"></asp:Label>
                    </td>
                    <td align="left">
                        <asp:Label ID="Label8" runat="server" CssClass="td_Subtitle" Text=":"></asp:Label>
                    </td>
                    <td align="left" colspan="4">
                        <asp:TextBox ID="txtProceedingRemark" runat="server" CssClass="Text" Height="78px"
                            TextMode="MultiLine" Width="272px"></asp:TextBox>
                        <span style="color: Red">*</span>
                    </td>
                </tr>
                <tr id="trUpload" runat="server" valign="top">
                    <td align="left" class="td_Subtitle">
                        <asp:Label ID="Label10" runat="server" CssClass="td_Subtitle" Text="Upload Hearing File"></asp:Label>
                    </td>
                    <td align="left">
                        <asp:Label ID="Label13" runat="server" CssClass="td_Subtitle" Text=":"></asp:Label>
                    </td>
                    <td>
                        <asp:FileUpload ID="FUpOption" runat="server" />
                        &nbsp;
                        <asp:Button ID="btnUpload" runat="server" CssClass="button" OnClientClick="ClearMsg();"
                            Text="Upload" Width="100px" OnClick="btnUpload_Click" />
                    </td>
                    <%--<td style="width: 52%">
                        <asp:HyperLink ID="HyperLink1" runat="server" CssClass="LinkButton" NavigateUrl="~/Documents/HearingUpdate_Template.xlsx">Download sample file</asp:HyperLink>
                        &nbsp;
                        <asp:LinkButton ID="lnkExContractDwn" runat="server" Visible="false">Download Exception Contract</asp:LinkButton>
                    </td>--%>
                </tr>
                <%--</table>
                        </asp:Panel>
                    </td>
                </tr>--%>
            </table>
            <table width="100%">
                <tr>
                    <td style="width: 48%">
                        <asp:Panel runat="server" ID="pnlException" CssClass="Pannel">
                            <asp:GridView Font-Bold="false" ID="gvException" Width="90%" runat="server" AutoGenerateColumns="False"
                                CssClass="GridStyle" Font-Size="7pt" EmptyDataText="No Exception Contracts">
                                <HeaderStyle ForeColor="White" Font-Bold="true" BackColor="#787878" />
                                <Columns>
                                    <asp:BoundField DataField="contract" HeaderText="Contract No" />
                                    <asp:BoundField DataField="casetransactionno" HeaderText="Case Transaction No" />
                                    <asp:BoundField DataField="nexthearingdate" HeaderText="Next Hearing Date" />
                                    <asp:BoundField DataField="Reason" HeaderText="Reason To Fail" />
                                </Columns>
                            </asp:GridView>
                        </asp:Panel>
                    </td>
                    <td style="width: 2%">
                    </td>
                    <td style="width: 48%">
                        <asp:Panel runat="server" ID="pnlSuccess" CssClass="Pannel">
                            <asp:GridView Font-Bold="false" ID="gvSuccess" Width="90%" runat="server" AutoGenerateColumns="False"
                                CssClass="GridStyle" Font-Size="7pt" EmptyDataText="No Legal Contracts">
                                <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878" />
                                <Columns>
                                    <asp:BoundField DataField="contract" HeaderText="Contract No" />
                                    <asp:BoundField DataField="casetransactionno" HeaderText="Case Transaction No" />
                                    <asp:BoundField DataField="nexthearingdate" HeaderText="Next Hearing Date" />
                                </Columns>
                            </asp:GridView>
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
                <tr valign="top">
                    <td align="left" style="width: 20%">
                        <asp:Label ID="Label22" runat="server" CssClass="td_Subtitle" Text="Select Arbitrator"></asp:Label>
                    </td>
                    <td style="width: 1%">
                        :
                    </td>
                    <td>
                        <asp:TextBox ID="txtAdvocate" runat="server" Width="150px" CssClass="Text"></asp:TextBox>
                        <span style="color: Red">*</span>
                        <asp:LinkButton ID="LinkButton1" CssClass="Text" OnClientClick="javascript:GetLookupDtlLD();"
                            Text="Select" runat="server" />
                        <asp:HiddenField ID="hdn_ArbSeq" runat="server" />
                    </td>
                </tr>
                <tr>
                    <td colspan="3">
                        <br />
                    </td>
                </tr>
                <tr valign="top">
                    <td>
                    </td>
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
