<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/AkshPatal.Master" AutoEventWireup="true"
    CodeBehind="OrderUpdateBulkCreation.aspx.cs" Inherits="AkshPatal.Transaction.CaseTracking.OrderUpdateBulkCreation" %>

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
            var winSettings = "center:yes;resizable:no;dialogHeight:500px;dialogWidth:920px;";
            var myArgs1 = window.showModalDialog("../../Master/CommonSearch/Lkp_Employee.aspx?Code=2", myArgs1, winSettings);
            if (myArgs1 == null) {
            }
            else {
                document.getElementById('ContentPlaceHolder1_txtAdvocate').value = myArgs1[1];
                document.getElementById('ContentPlaceHolder1_hdn_ArbSeq').value = myArgs1[0];
                PageMethods.BindAllocHdrSeqforDownload(myArgs1[0]);
            }
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <fieldset id="fsRequestFor" runat="server" class="Fieldset" style="width: 100%;">
        <legend>
            <asp:Label ID="Label12" runat="server" CssClass="td_Subtitle" Text="Award Creation"></asp:Label></legend>
        <table width="100%">
            <tr>
                <td align="left">
                    <asp:RadioButtonList ID="rdbAwardSelection" runat="server" RepeatDirection="Horizontal"
                        CssClass="td_Subtitle" AutoPostBack="true" OnSelectedIndexChanged="rdbAwardSelection_SelectedIndexChanged">
                        <asp:ListItem Value="DL">Award DownLoad</asp:ListItem>
                        <asp:ListItem Value="UP">Award Creation</asp:ListItem>
                    </asp:RadioButtonList>
                </td>
            </tr>
        </table>
    </fieldset>
    <asp:Panel ID="PnlAwardUpload" Visible="false" runat="server">
        <fieldset id="Fieldset1" runat="server" class="Fieldset" style="width: 100%;">
            <legend>
                <asp:Label ID="Label1" runat="server" CssClass="td_Subtitle" Text="Award Upload"></asp:Label></legend>
            <table width="100%">
                <tr>
                    <td colspan="4">
                        <asp:Panel ID="mainpanel" runat="server" Width="90%">
                            <table>
                                <tr valign="top">
                                    <td align="left" style="width: 20%">
                                        <asp:Label ID="Label21" runat="server" CssClass="td_Subtitle" Text="Select Arbitrator"></asp:Label>
                                    </td>
                                    <td align="left" style="width: 1%">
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
                                <%--<tr valign="top" id="TRHearingNoCreation" runat="server" visible="false">
                                    <td class="td_Subtitle">
                                        <asp:Label ID="Label2" runat="server" CssClass="td_Subtitle" Text="Hearing No"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label18" runat="server" CssClass="td_Subtitle" Text=":"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="ddlHearingHdrSeqCreation" CssClass="DropWondStyle" runat="server"
                                            Width="200px" AutoPostBack="true" OnSelectedIndexChanged="ddlHearingHdrSeqCreation_SelectedIndexChanged">
                                        </asp:DropDownList>
                                        <span style="color: Red">*</span> &nbsp;
                                    </td>
                                </tr>
                                <tr valign="top">
                                    <td class="td_Subtitle">
                                        <asp:Label ID="Label3" runat="server" CssClass="td_Subtitle" Text="Award Code"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label4" runat="server" CssClass="td_Subtitle" Text=":"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtAwardCode" runat="server" MaxLength="50" Width="190px" CssClass="Text"></asp:TextBox>
                                        <span style="color: Red">*</span>
                                    </td>
                                </tr>
                                <tr valign="top" id="TRAwardDate" runat="server" visible="false">
                                    <td class="td_Subtitle">
                                        <asp:Label ID="Label5" runat="server" CssClass="td_Subtitle" Text="Award Date"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label6" runat="server" CssClass="td_Subtitle" Text=":"></asp:Label>
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:TextBox ID="txtAwardDate" Text="DD/MM/YYYY" Width="170px" CssClass="Text" runat="server"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr valign="top">
                                    <td class="td_Subtitle">
                                        <asp:Label ID="Label7" runat="server" CssClass="td_Subtitle" Text="Judgement Category"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label8" runat="server" CssClass="td_Subtitle" Text=":"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="ddlJudgementCategory" CssClass="DropWondStyle" runat="server"
                                            Width="200px">
                                        </asp:DropDownList>
                                        <span style="color: Red">*</span> &nbsp;
                                    </td>
                                </tr>
                                <tr valign="top">
                                    <td class="td_Subtitle">
                                        <asp:Label ID="Label26" runat="server" CssClass="td_Subtitle" Text="Order Favoured To"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label27" runat="server" CssClass="td_Subtitle" Text=":"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="ddlOrderFavouredTo" CssClass="DropWondStyle" runat="server"
                                            Width="200px">
                                            <asp:ListItem Value="M" Text="Mahindra"></asp:ListItem>
                                            <asp:ListItem Value="C" Text="Opposite Party"></asp:ListItem>
                                        </asp:DropDownList>
                                        <span style="color: Red">*</span> &nbsp;
                                    </td>
                                </tr>--%>
                                <tr valign="top">
                                    <td class="td_Subtitle">
                                        <asp:Label ID="Label14" runat="server" CssClass="td_Subtitle" Text="Proceeding Remark"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label15" runat="server" CssClass="td_Subtitle" Text=":"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtProceedingRemark" runat="server" MaxLength="500" TextMode="MultiLine"
                                            Width="250px" CssClass="Text" Style="resize: none"></asp:TextBox>
                                        <span style="color: Red">*</span>
                                    </td>
                                </tr>
                                <tr valign="top">
                                    <td class="td_Subtitle">
                                        <asp:Label ID="Label28" runat="server" CssClass="td_Subtitle" Text="Award Description"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label29" runat="server" CssClass="td_Subtitle" Text=":"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtAwardDescription" runat="server" Style="resize: none" TextMode="MultiLine"
                                            Width="250px" MaxLength="500" CssClass="Text"></asp:TextBox>
                                        <span style="color: Red">*</span>
                                    </td>
                                </tr>
                                <tr valign="top" id="trUpload" runat="server">
                                    <td class="td_Subtitle">
                                        <asp:Label ID="Label10" runat="server" CssClass="td_Subtitle" Text="Upload Award File"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label13" runat="server" CssClass="td_Subtitle" Text=":"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:FileUpload ID="FUpOption" runat="server" /><%--onchange="ClearMsg()"--%>
                                        &nbsp;<asp:Button ID="btnUpload" runat="server" CssClass="button" Text="Upload" Width="100px"
                                            OnClick="btnUpload_Click" />
                                    </td>
                                    <td>
                                        &nbsp;
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </td>
                </tr>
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
                                    <asp:BoundField DataField="awarddate" HeaderText="Award Date" />
                                    <asp:BoundField DataField="decretalamount" HeaderText="Decremental Amount" />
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
                                    <asp:BoundField DataField="awarddate" HeaderText="Award Date" />
                                    <asp:BoundField DataField="decretalamount" HeaderText="Decremental Amount" />
                                </Columns>
                            </asp:GridView>
                        </asp:Panel>
                    </td>
                </tr>
            </table>
        </fieldset>
    </asp:Panel>
    <asp:Panel ID="PnlAwardDownload" runat="server" Visible="false" Width="100%">
        <fieldset id="fldAwardDownload" runat="server" class="Fieldset" style="width: 100%;">
            <legend>
                <asp:Label ID="Label11" runat="server" CssClass="td_Subtitle" Text="Award Download"></asp:Label></legend>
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
                <%--<tr valign="top" id="TRHearingNoDownLoad" runat="server" visible="false">
                    <td align="left">
                        <asp:Label ID="Label9" runat="server" CssClass="td_Subtitle" Text="Select Hearing No"></asp:Label>
                    </td>
                    <td>
                        :
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlHearingHdrSeq" CssClass="DropWondStyle" runat="server" AutoPostBack="True"
                            Width="200px">
                        </asp:DropDownList>
                        <span style="color: Red">*</span> &nbsp;
                        <br />
                    </td>
                </tr>--%>
                <tr valign="top">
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
                            OnClick="btnDownload_Click" />
                    </td>
                </tr>
            </table>
        </fieldset>
    </asp:Panel>
</asp:Content>
