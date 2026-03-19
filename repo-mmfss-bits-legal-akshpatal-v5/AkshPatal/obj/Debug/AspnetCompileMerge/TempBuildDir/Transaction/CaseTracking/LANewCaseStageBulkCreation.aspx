<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/AkshPatal.Master" AutoEventWireup="true"
    CodeBehind="LANewCaseStageBulkCreation.aspx.cs" Inherits="AkshPatal.Transaction.CaseTracking.LANewCaseStageBulkCreation" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script language="javascript" type="text/javascript">
        function ResourcePopup(obj) {
            var myArgs = new Array();
            var winSettings = "dialogLeft:380px ;dialogTop:160px;center:yes;resizable:no;dialogHeight:500px;dialogWidth:700px";
            var myArgs = window.showModalDialog("../../Master/CommonSearch/LookUp.aspx", myArgs, winSettings);
            if (myArgs == null) {
            }
            else {
                document.getElementById('ContentPlaceHolder1_txtCaseStage').value = myArgs[1];
                document.getElementById('ContentPlaceHolder1_hdn_Code').value = myArgs[0];
                //document.getElementById("<%=txtCaseStage.ClientID %>").disabled = false;
                PageMethods.BindSubCaseStage(myArgs[0]);
            }
        }

        function GetLookupDtlLD() { 
            var myArgs1 = new Array();
            var winSettings = "dialogLeft:380px ;dialogTop:160px;center:yes;resizable:no;dialogHeight:500px;dialogWidth:920px";
            var myArgs1 = window.open("../../Master/CommonSearch/Lkp_Employee3.aspx?Code=1", myArgs1, winSettings);
            //if (myArgs1 == null) {
            //}
            //else {
            //    document.getElementById('ContentPlaceHolder1_txtArbitratorCode').value = myArgs1[1];
            //    document.getElementById('ContentPlaceHolder1_hdn_ArbSeq').value = myArgs1[0];
            //}
        }

        function GetLookupDtlUpld() {
            var myArgs1 = new Array();
            var winSettings = "dialogLeft:380px ;dialogTop:160px;center:yes;resizable:no;dialogHeight:500px;dialogWidth:920px";
            var myArgs1 = window.open("../../Master/CommonSearch/Lkp_Employee4.aspx?Code=1", myArgs1, winSettings);
            //if (myArgs1 == null) {
            //}
            //else {
            //    document.getElementById('ContentPlaceHolder1_txtArbitratorCode_Upld').value = myArgs1[1];
            //    document.getElementById('ContentPlaceHolder1_hdn_ArbSeq_Upld').value = myArgs1[0];
            //}
        }
    </script>
    <%--<tr>
                    <td valign="top" align="left" class="td_Subtitle">
                        <asp:Label ID="Label4" runat="server" CssClass="td_Subtitle" Text="Select Case No : "></asp:Label>
                        &nbsp;&nbsp;
                    </td>
                    <td valign="top" align="left" width="5px">
                        :
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlCaseTranSeqUpload" TabIndex="3" CssClass="DropWondStyle"
                            runat="server" AutoPostBack="True" Width="150px" OnSelectedIndexChanged="ddlCaseTranSeqUpload_SelectedIndexChanged">
                            <asp:ListItem Value="0">Please Select</asp:ListItem>
                        </asp:DropDownList>
                        <span style="color: Red">*</span> &nbsp;
                        <br />
                    </td>
                    <td valign="top" align="left" class="td_Subtitle" width="15%">
                    </td>
                    <td valign="top" align="left" width="5px">
                    </td>
                    <td valign="top" align="left" colspan="4">
                    </td>
                </tr>--%>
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
    <asp:Panel ID="PnlCaseStageUpload" Visible="false" CssClass="Pannel" runat="server">
        <fieldset id="Fieldset1" runat="server" class="Fieldset" style="width: 100%;">
            <legend>
                <asp:Label ID="Label1" runat="server" CssClass="td_Subtitle" Text="CaseStage Upload">
                </asp:Label>
            </legend>
            <table width="100%">
                <tr>
                    <td valign="top" align="left" width="20%" class="td_Subtitle">
                        Arbitrator
                    </td>
                    <td valign="top" align="left" width="5px">
                        :
                    </td>
                    <td class="td_Subtitle"  align="left">
                        <asp:TextBox AutoPostBack="false" ID="txtArbitratorCode_Upld" runat="server" CssClass="Text"
                            OnTextChanged="txtArbitratorCode_Upld_TextChanged" />
                        &nbsp;
                        <asp:LinkButton ID="lnkLookup_Upld" runat="server" OnClientClick="javascript:GetLookupDtlUpld();"
                            CausesValidation="False">Select</asp:LinkButton>
                        <asp:HiddenField ID="hdn_ArbSeq_Upld" runat="server" />
                    </td>
                    <td valign="top" align="left" class="td_Subtitle" width="15%" rowspan="4">
                        &nbsp;&nbsp;&nbsp;&nbsp; <b>&nbsp;&nbsp;
                            <asp:Label ID="Label13" runat="server" CssClass="td_Subtitle" Text="Case Stage Code Detail"
                                Visible="False" Font-Bold="true"></asp:Label></b>
                        <br />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:Label ID="lbldetailTable" runat="server"></asp:Label>
                    </td>
                    <td valign="top" align="left" width="5px">
                    </td>
                    <td valign="top" align="left">
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="20%" class="td_Subtitle">
                        Case Stage Upload Code
                    </td>
                    <td valign="top" align="left" width="5px">
                        :
                    </td>
                    <td valign="top">
                        <asp:TextBox ID="txtCaseStageCode" runat="server" TabIndex="1" MaxLength="15" Width="150px"
                            CssClass="Text"></asp:TextBox>
                        <span style="color: Red">*</span>
                    </td>
                    <td valign="top" align="left" width="5px">
                    </td>
                    <td valign="top" align="left">
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="20%" class="td_Subtitle">
                        <asp:Label ID="Label2" runat="server" CssClass="td_Subtitle" Visible="false" Text="Select Allocation Type"></asp:Label>
                    </td>
                    <td valign="top" align="left" width="5px">
                        <%--:--%>
                    </td>
                    <td class="td_Subtitle">
                        <asp:RadioButtonList ID="rdbAllocation_Upld" runat="server" CssClass="button" Width="150px"
                            Visible="false" AutoPostBack="true" RepeatDirection="Horizontal" OnSelectedIndexChanged="rdbAllocation_Upld_SelectedIndexChanged">
                            <%--<asp:ListItem Value="S">Single</asp:ListItem>--%>
                            <asp:ListItem Value="M" Enabled="true" Selected="True">Multiple</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                    <td valign="top" align="left" width="5px">
                    </td>
                    <td valign="top" align="left">
                    </td>
                </tr>
                <tr id="trSingle_Upld" runat="server" visible="false">
                    <td valign="top" align="left" width="20%" class="td_Subtitle">
                        <asp:Label ID="Label3" runat="server" CssClass="td_Subtitle" Text="Select Allocation No"></asp:Label>
                        &nbsp;&nbsp;
                    </td>
                    <td valign="top" align="left" width="5px">
                        :
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlAllocHdrSeqUpload" TabIndex="2" CssClass="DropWondStyle"
                            runat="server" Width="150px">
                            <asp:ListItem Value="0">Please Select</asp:ListItem>
                        </asp:DropDownList>
                        <span style="color: Red">*</span> &nbsp;
                        <br />
                    </td>
                    <td valign="top" align="left" width="5px">
                    </td>
                    <td valign="top" align="left">
                    </td>
                </tr>
                <%--<tr>
                    <td valign="top" align="left" class="td_Subtitle">
                        <asp:Label ID="Label4" runat="server" CssClass="td_Subtitle" Text="Select Case No : "></asp:Label>
                        &nbsp;&nbsp;
                    </td>
                    <td valign="top" align="left" width="5px">
                        :
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlCaseTranSeqUpload" TabIndex="3" CssClass="DropWondStyle"
                            runat="server" AutoPostBack="True" Width="150px" OnSelectedIndexChanged="ddlCaseTranSeqUpload_SelectedIndexChanged">
                            <asp:ListItem Value="0">Please Select</asp:ListItem>
                        </asp:DropDownList>
                        <span style="color: Red">*</span> &nbsp;
                        <br />
                    </td>
                    <td valign="top" align="left" class="td_Subtitle" width="15%">
                    </td>
                    <td valign="top" align="left" width="5px">
                    </td>
                    <td valign="top" align="left" colspan="4">
                    </td>
                </tr>--%>
                <tr id="trCaseStage" runat="server" visible="false">
                    <td valign="top" align="left" class="td_Subtitle">
                        Current Case Stage
                    </td>
                    <td valign="top" align="left" width="5px">
                        :
                    </td>
                    <td valign="top" align="left" class="td_Subtitle">
                        <%--<asp:DropDownList ID="ddlCaseStage" Width="155px" runat="server" AutoPostBack="true"
                            AppendDataBoundItems="true" CssClass="DropWondStyle" OnSelectedIndexChanged="ddlCaseStage_SelectedIndexChanged">
                        </asp:DropDownList>--%>
                        <asp:TextBox ID="txtCaseStage" runat="server" TabIndex="4" CssClass="Text" OnTextChanged="txtCaseStage_TextChanged"
                            AutoPostBack="true"></asp:TextBox>
                        <span style="color: Red">*</span>
                        <asp:LinkButton ID="lnkSelect" OnClientClick="ResourcePopup(this); return false;"
                            Text="Select" runat="server" />
                        <asp:HiddenField ID="hdn_Code" runat="server" />
                    </td>
                    <td valign="top" align="left" class="td_Subtitle" width="15%">
                            <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="~/Documents/CaseStage.xlsx"
                            CssClass="LinkButton">Download sample file</asp:HyperLink>&nbsp;
                    </td>
                    <td valign="top" align="left" width="5px">
                    </td>
                    <td valign="top" align="left">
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
                        <asp:DropDownList ID="ddlSubCaseStage" TabIndex="5" Width="155px" runat="server"
                            AppendDataBoundItems="true" CssClass="DropWondStyle">
                            <asp:ListItem Value="0">Please Select</asp:ListItem>
                        </asp:DropDownList>
                        <span style="color: Red">*</span>
                    </td>
                    <td valign="top" align="left" class="td_Subtitle" width="15%">
                    </td>
                    <td valign="top" align="left" width="5px">
                    </td>
                    <td valign="top" align="left">
                    </td>
                </tr>
                <tr>
                    <asp:Label Visible="false" ID="lblCaseStage" CssClass="Text" runat="server"></asp:Label>
                    <td valign="top" align="left" class="td_Subtitle" width="15%">
                        Remark
                    </td>
                    <td valign="top" align="left" width="5px">
                        :
                    </td>
                    <td valign="top" align="left" colspan="4">
                        <asp:TextBox ID="txtProceedingRemark" TabIndex="6" runat="server" TextMode="MultiLine"
                            Height="78px" Width="214px" CssClass="Text"></asp:TextBox>
                        <span style="color: Red">*</span>
                    </td>
                </tr>
                <tr valign="top" id="trUpload" runat="server">
                    <td valign="top" align="left" class="td_Subtitle" width="15%">
                        Upload CaseStage File
                    </td>
                    <td valign="top" align="left" width="5px">
                        :
                    </td>
                    <td style="width: 12%">
                        <asp:FileUpload ID="FUpOption" runat="server" />
                    </td>
                    <td style="width: 52%">
                    </td>
                </tr>
                <tr runat="server" id="trControls">
                    <td colspan="6">
                        <%--<asp:DataGrid ID="dg" runat="server" BorderWidth="0" Width="90%" AutoGenerateColumns="false"
                            Style="font-family: verdana; font-size: 8pt;">--%>
                        <asp:GridView ID="gvControl" Width="55%" Font-Size="8pt" Font-Names="Verdana" AutoGenerateColumns="False"
                            runat="server" BorderStyle="0" OnRowDataBound="gvControl_RowDataBound">
                            <Columns>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:Label ID="lblDocument" Text='<%#Eval("DocumentName") %>' Font-Bold="false" runat="server"></asp:Label>
                                        <asp:Label ID="lblMan" Text="*" Visible="false" Font-Bold="false" runat="server"
                                            ForeColor="Red"></asp:Label>
                                        <asp:Label ID="lblDoc_Config_ID" Text='<%#Eval("ID") %>' Visible="false" Font-Bold="false"
                                            runat="server" ForeColor="Red"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:Label ID="lblCol" Text=":" runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblMandatory" Text='<%#Eval("Mandatory") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblType" Text='<%#Eval("Type") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:FileUpload ID="gvFUpOption" runat="server" />
                                        <asp:Label ID="lblTypeofFile" ForeColor="Blue" runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                        <%--</asp:DataGrid>--%>
                    </td>
                </tr>
                <tr>
                    <td colspan="6">
                        <asp:Panel GroupingText="Note"  runat="server" BackColor="White" Width="80%">
                            <table>
                                <tr>
                                    <td>
                                        <asp:Label runat="server" ForeColor="Black" CssClass="td_Subtitle" Text="For Document upload : - LAMP_<<casestage>>_<<contractnumber>><br />Ex. LAMP_NG_(Contract Number) for notice generation case stage<br /> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp; LAMP_AWD_(Contract Number) for award case stage "></asp:Label>
                                    </td>
                                     <td>
                                      &nbsp; &nbsp; &nbsp;
                                     </td>
                                    <td>
                                       <asp:Label ID="Label4"  ForeColor="Black" runat="server" CssClass="td_Subtitle" Text="For Document acknowledgment upload : - LAMP_<>_ACK_<> <br /> Ex. LAMP_NG_ACK_(Contract Number) for notice generation case stage <br /> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp; LAMP_AWD_ACK_(Contract Number) for award case stage "></asp:Label>
                                        <br />
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </td>
                </tr>
                <%--<tr style="display: none;">
                    <td valign="top" align="center" class="td_Subtitle" width="15%" colspan="5">
                        <asp:Label ID="lblUploadMessage" runat="server" CssClass="Label" Visible="false"
                            ForeColor="Blue"></asp:Label>&nbsp;
                        <asp:Button ID="btnUpload" runat="server" CssClass="button" Text="Upload" Width="100px"
                            OnClientClick="ClearMsg();" />
                    </td>
                </tr>--%>
            </table>
        </fieldset>
    </asp:Panel>
    <%--</ContentTemplate>
    </asp:UpdatePanel>--%>
    <asp:Panel ID="PnlCaseStageDownload" runat="server" Visible="false" Width="100%">
        <fieldset id="fldCaseStageDownload" runat="server" class="Fieldset" style="width: 100%;">
            <legend>
                <asp:Label ID="Label11" runat="server" CssClass="td_Subtitle" Text="CaseStage Download"></asp:Label></legend>
            <table align="center" class="defaultStyle" style="border: 1px solid #787878" width="100%">
                <tr>
                    <td valign="middle" align="right">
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
                    <td valign="middle" align="right">
                        <asp:Label ID="lblType" runat="server" CssClass="td_Subtitle" Visible="false" Text="Select Allocation Type : "></asp:Label>
                        <span style="color: Red">*</span> &nbsp;&nbsp;
                    </td>
                    <td class="td_Subtitle">
                        <asp:RadioButtonList ID="rdbAllocation" runat="server" CssClass="button" Width="150px"
                            Visible="false" AutoPostBack="true" RepeatDirection="Horizontal" OnSelectedIndexChanged="rdbAllocation_SelectedIndexChanged">
                            <%--<asp:ListItem Value="S">Single</asp:ListItem>--%>
                            <asp:ListItem Value="M" Enabled="true" Selected="True">Multiple</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr id="trSingle" runat="server" visible="false">
                    <td valign="middle" align="right">
                        <asp:Label ID="Label9" runat="server" CssClass="td_Subtitle" Text="Select Allocation No : "></asp:Label><span
                            style="color: Red">*</span> &nbsp;&nbsp;
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlAllocHdrSeq" CssClass="DropWondStyle" runat="server" Width="150px">
                            <asp:ListItem Value="0">Please Select</asp:ListItem>
                        </asp:DropDownList>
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
                            OnClick="btnDownload_Click" />
                    </td>
                </tr>
            </table>
        </fieldset>
    </asp:Panel>
</asp:Content>
