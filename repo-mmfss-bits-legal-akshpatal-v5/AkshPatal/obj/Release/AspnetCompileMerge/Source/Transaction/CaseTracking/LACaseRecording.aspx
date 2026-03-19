<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/AkshPatal.Master" AutoEventWireup="true"
    CodeBehind="LACaseRecording.aspx.cs" Inherits="AkshPatal.Transaction.CaseTracking.LACaseRecording" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <script language="javascript" type="text/javascript">
        function ResourcePopup(obj) {
            var myArgs = new Array();
            var winSettings = "center:yes;resizable:no;dialogHeight:500px;dialogWidth:700px;";

            var myArgs = window.showModalDialog("../../Master/CommonSearch/Lkp_Employee.aspx", myArgs, winSettings);
            if (myArgs == null) {

            }
            else {

                document.getElementById('ContentPlaceHolder1_txtEntityID').value = myArgs[1];
                document.getElementById('ContentPlaceHolder1_hdn_Code').value = myArgs[0];
                document.getElementById('ContentPlaceHolder1_hdn_Type').value = myArgs[2];
                document.getElementById("<%=txtEntityID.ClientID %>").disabled = false;


            }
        }
    </script>
    <style type="text/css">
        .style2
        {
            font-size: 9pt;
            font-family: Verdana;
            font-weight: normal;
            width: 162px;
        }
        .style3
        {
            width: 9px;
        }
        .style4
        {
            width: 196px;
        }
        .style5
        {
            font-size: 9pt;
            font-family: Verdana;
            font-weight: normal;
            width: 189px;
        }
        .style6
        {
            width: 8px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <table width="800px">
        <tr>
            <td>
                <fieldset class="Pannel">
                    <legend>Case Transaction Details</legend>
                    <table class="td_Subtitle">
                        <tr valign="top">
                            <td>
                                <asp:Label ID="lblCRCaseFiledBy" runat="server" Text="Case Filed By"></asp:Label>
                            </td>
                            <td>
                                :
                            </td>
                            <td class="td_Subtitle">
                                <asp:DropDownList ID="ddlCaseFiledBy" TabIndex="2" runat="server" Width="155px" CssClass="DropWondStyle"
                                    AppendDataBoundItems="true">
                                    <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                                </asp:DropDownList>
                                <span style="color: Red">*</span>
                            </td>
                        </tr>
                        <tr valign="top">
                            <td class="td_Subtitle">
                                <asp:Label ID="lblForCompany" runat="server" Text="For Company"></asp:Label>
                            </td>
                            <td>
                                :
                            </td>
                            <td class="td_Subtitle">
                                <asp:DropDownList ID="ddlForCompany" AutoPostBack="true" TabIndex="3" runat="server"
                                    Width="130px" CssClass="DropWondStyle" AppendDataBoundItems="true" OnSelectedIndexChanged="ddlForCompany_SelectedIndexChanged">
                                    <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                                </asp:DropDownList>
                                <span style="color: Red">*</span>
                            </td>
                            <td class="td_Subtitle">
                                <asp:Label ID="lblContractNo" runat="server" Text="Contract No."></asp:Label>
                            </td>
                            <td>
                                :
                            </td>
                            <td class="td_Subtitle">
                                <asp:TextBox ID="txtContractNo" Enabled="false" TabIndex="4" Width="150px" CssClass="Text"
                                    runat="server" AutoPostBack="true"></asp:TextBox>
                                <span style="color: Red">*</span>
                            </td>
                            <td align="right">
                                <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="button" OnClick="btnSearch_Click"
                                    Width="80px" />
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>
        <tr>
            <td>
                <asp:UpdatePanel runat="server" ID="upCustomerdtl">
                    <ContentTemplate>
                        <asp:Panel ID="pCustomerdtl" CssClass="Pannel" runat="server" Visible="false" GroupingText="Customer Details">
                            <table width="100%" class="td_Subtitle">
                                <tr valign="top" class="td_Subtitle">
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lblCustomerName" runat="server" Text="Customer Name"></asp:Label>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtCustomerName" TabIndex="5" CssClass="Text" Enabled="false" runat="server"></asp:TextBox>
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lblLoanAmount" runat="server" Text="Loan Amount"></asp:Label>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtLoanAmount" TabIndex="6" CssClass="Text" Enabled="false" runat="server"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr valign="top">
                                    <td class="td_Subtitle">
                                        <asp:Label ID="Label3" runat="server" Text="Contract Branch"></asp:Label>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtContractBranch" TabIndex="7" CssClass="Text" Enabled="false"
                                            runat="server"></asp:TextBox>
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lblContractDate" runat="server" Text="Contract Date"></asp:Label>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtContractDate" TabIndex="8" CssClass="Text" Enabled="false" runat="server"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lblOutstanding" runat="server" Text="Outstanding"></asp:Label>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtOutstanding" TabIndex="9" CssClass="Text" Enabled="false" runat="server"></asp:TextBox>
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lblMarketingExecutive" runat="server" Text="Marketing Executive"></asp:Label>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtMarketingExecutive" TabIndex="10" CssClass="Text" Enabled="false"
                                            runat="server"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr valign="top">
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lblAssetDescription" runat="server" Text="Asset Description"></asp:Label>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtAssetDescription" TabIndex="11" CssClass="Text" Enabled="false"
                                            runat="server"></asp:TextBox>
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lblNPAIndicator" runat="server" Text="NP Indicator"></asp:Label>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtNPIndicator" TabIndex="12" CssClass="Text" Enabled="false" runat="server"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr valign="top">
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lblCustomerCellNo" runat="server" Text="Customer Cell No."></asp:Label>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtCustomerCellNo" TabIndex="13" CssClass="Text" Enabled="false"
                                            runat="server"></asp:TextBox>
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lblCustomerLandLine" runat="server" Text="Customer LandLine"></asp:Label>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtCustLandLine" TabIndex="14" CssClass="Text" Enabled="false" runat="server"></asp:TextBox>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr>
            <td>
                <asp:UpdatePanel runat="server" ID="UpContractDetails">
                    <ContentTemplate>
                        <asp:Panel ID="PnlUpContractDetails" CssClass="Pannel" runat="server" Visible="false"
                            GroupingText="Contract Details">
                            <table width="100%" class="td_Subtitle">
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
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr>
            <td>
                <asp:UpdatePanel runat="server" ID="UpdatePanel1">
                    <ContentTemplate>
                        <asp:Panel ID="Panel1" Visible="false" CssClass="Pannel" runat="server" GroupingText="Description">
                            <table class="td_Subtitle" width="100%">
                                <tr valign="middle">
                                    <td class="td_Subtitle" valign="middle">
                                        <asp:Label ID="Label1" runat="server" Text="Case Type"></asp:Label>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lblcasetype" runat="server"></asp:Label>
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="Label2" runat="server" Text="Court Case No."></asp:Label>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:Label ID="lblccaseno" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr valign="top">
                                    <td class="td_Subtitle">
                                        <asp:Label ID="Label4" runat="server" Text="Outstanding"></asp:Label>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:Label ID="lblout" runat="server"></asp:Label>
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="Label5" runat="server" Text="Jurisdiction Branch"></asp:Label>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:Label ID="lbljuribranch" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr valign="top">
                                    <td class="td_Subtitle">
                                        <asp:Label ID="Label6" runat="server" Text="Claim Amount"></asp:Label>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:Label ID="lblcamt" runat="server"></asp:Label>
                                        <td class="td_Subtitle">
                                            <asp:Label ID="Label7" runat="server" Text="Assign Advocate"></asp:Label>
                                        </td>
                                        <td>
                                            :
                                        </td>
                                        <td>
                                            <asp:Label ID="lbladvocate" runat="server"></asp:Label>
                                        </td>
                                </tr>
                                <tr valign="top">
                                    <td class="td_Subtitle">
                                        <asp:Label ID="Label8" runat="server" Text="Date Of Filing"></asp:Label>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td valign="top" class="td_Subtitle">
                                        <asp:Label ID="lbldatefiling" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr valign="top">
                                    <td class="td_Subtitle">
                                        <asp:Label ID="Label9" runat="server" Text="Nature of Proceeding"></asp:Label>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:Label ID="lblnproceeding" runat="server"></asp:Label>
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="Label10" runat="server" Text="Court Type"></asp:Label>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:Label ID="lblctype" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr valign="top">
                                    <td class="td_Subtitle">
                                        <asp:Label ID="Label11" runat="server" Text="Case Description"></asp:Label>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:Label ID="casedesc" runat="server"></asp:Label>
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="Label12" runat="server" Text="Court Name"></asp:Label>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:Label ID="lblCname" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <%--<td class="td_Subtitle">
                                        <asp:Label ID="Label13" runat="server" Text="Case Stage"></asp:Label>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:Label ID="lblcstage" runat="server"></asp:Label>
                                    </td>--%>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="Label15" runat="server" Text="Address"></asp:Label>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:Label ID="lbladdress" runat="server"></asp:Label>
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="Label14" runat="server" Text="Case Owner"></asp:Label>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:Label ID="lblCaseOwner" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="Tr1" valign="top" runat="server" visible="false">
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lblAll" runat="server" Text="Allegation"></asp:Label>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <%--<div style="height: 100px; overflow-x: hidden; overflow: auto; width: 150px; border-style: solid;
                                            border-color: #7f9db9; border-width: 1px">
                                            <asp:CheckBoxList ID="cbAll" Enabled="false" runat="server" AppendDataBoundItems="true"
                                                Font-Names="Verdana" Font-Size="9pt" Width="150px">
                                            </asp:CheckBoxList>
                                        </div>--%>
                                        <asp:DropDownList ID="ddlAllegationEdit" Width="155px" CssClass="DropWondStyle" AutoPostBack="true"
                                            runat="server" OnSelectedIndexChanged="ddlAllegation_SelectedIndexChanged">
                                            <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                                        </asp:DropDownList>
                                        <span style="color: Red">*</span>
                                    </td>
                                </tr>
                                <tr id="Tr2" valign="top" runat="server" visible="false">
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lblSubAllEdit" runat="server" Text=" Sub Allegation"></asp:Label>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="ddlSubAllegationEdit" Width="155px" CssClass="DropWondStyle"
                                            AutoPostBack="true" runat="server" AppendDataBoundItems="true">
                                            <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                                        </asp:DropDownList>
                                        <span style="color: Red">*</span>
                                        <asp:Button ID="btnAddEdit" runat="server" Text="Add Allegation" CssClass="button"
                                            Width="100px" OnClick="btnAdd_Click" />
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr>
            <td>
                <asp:Panel ID="PnlAllegationDetails" Visible="false" CssClass="Pannel" runat="server"
                    GroupingText="Allegations">
                    <table width="100%">
                        <tr>
                            <td>
                                <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                    <ContentTemplate>
                                        <asp:GridView ID="gvEdit" runat="server" Font-Bold="false" AutoGenerateColumns="false"
                                            Font-Size="9pt" Font-Names="Verdana" Width="90%">
                                            <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878" />
                                            <Columns>
                                                <asp:TemplateField>
                                                    <HeaderTemplate>
                                                        <table width="90%">
                                                            <tr>
                                                                <%--<td align="left" width="5%">
                                                                            &nbsp;
                                                                        </td>--%>
                                                                <td align="left" width="5%">
                                                                </td>
                                                                <td align="left" width="10%">
                                                                    SrNo
                                                                </td>
                                                                <td align="left" width="30%">
                                                                    Allegation
                                                                </td>
                                                                <td align="left" width="30%">
                                                                    Sub Allegation
                                                                </td>
                                                                <td align="left" width="15%">
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <table width="90%">
                                                            <tr>
                                                                <%--<td align="left" width="5%">
                                                                            <asp:LinkButton ID="lnkAppend" runat="server" CommandName="Show" CssClass="LinkButon"
                                                                                ForeColor="Blue" OnClick="lnkAppend_Click" Text='<%#Eval("SelectType") %>'></asp:LinkButton>
                                                                        </td>--%>
                                                                <td align="left" width="5%">
                                                                </td>
                                                                <td align="left" width="10%">
                                                                    <%# Container.DataItemIndex + 1 %>
                                                                </td>
                                                                <td align="left" width="30%">
                                                                    <asp:Label ID="lblAllegation" runat="server" Text='<%#Eval("Allegation") %>'></asp:Label>
                                                                    <%--<asp:HiddenField ID="hdnAllegationSeq" Visible="false" runat="server" Value='<%#Eval("AllegationSeq") %>' />--%>
                                                                </td>
                                                                <td align="left" width="30%">
                                                                    <asp:Label ID="lblSubAllegation" runat="server" Text='<%#Eval("SubAllegation") %>'></asp:Label>
                                                                    <%--<asp:HiddenField ID="hdnSubAllegationSeq" Visible="false" runat="server" Value='<%#Eval("SubAllegationSeq") %>' />--%>
                                                                </td>
                                                                <td align="left" width="15%">
                                                                    <asp:LinkButton ID="lnkRemove" Visible="false" runat="server" OnClick="lnkRemove_Click">Cancel</asp:LinkButton>
                                                                </td>
                                                            </tr>
                                                        </table>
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
            </td>
        </tr>
        <tr>
            <td>
                <asp:UpdatePanel runat="server" ID="upDetails">
                    <ContentTemplate>
                        <asp:Panel ID="pDetails" Visible="false" CssClass="Pannel" runat="server" GroupingText="Description">
                            <table class="td_Subtitle">
                                <tr valign="middle">
                                    <td class="td_Subtitle" valign="middle">
                                        <asp:Label ID="lbldCaseType" runat="server" Text="Case Type"></asp:Label>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:RadioButtonList ID="rbldCaseType" TabIndex="15" runat="server" AutoPostBack="true"
                                            RepeatDirection="Horizontal" OnSelectedIndexChanged="rbldCaseType_SelectedIndexChanged">
                                            <asp:ListItem Value="1" Text="New Record"></asp:ListItem>
                                            <asp:ListItem Value="2" Selected="True" Text="Old Record"></asp:ListItem>
                                        </asp:RadioButtonList>
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lblCourtCaseNo" runat="server" Text="Court Case No."></asp:Label>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtdCourtCaseNo" TabIndex="16" Width="150px" CssClass="Text" runat="server"></asp:TextBox>
                                        <ACKT:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender_txtdCourtCaseNo" runat="server"
                                            TargetControlID="txtdCourtCaseNo" WatermarkText="Auto Generated">
                                        </ACKT:TextBoxWatermarkExtender>
                                        <ACKT:FilteredTextBoxExtender ID="FilteredTextBoxExtender_txtdCourtCaseNo" runat="server"
                                            Enabled="True" FilterMode="ValidChars" ValidChars="/" FilterType="LowercaseLetters,UppercaseLetters,Numbers,Custom"
                                            TargetControlID="txtdCourtCaseNo">
                                        </ACKT:FilteredTextBoxExtender>
                                    </td>
                                </tr>
                                <tr valign="top">
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lbldOutstanding" runat="server" Text="Outstanding"></asp:Label>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtdOutstanding" TabIndex="17" Width="150px" CssClass="Text" runat="server"></asp:TextBox>
                                        <ACKT:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" Enabled="True"
                                            FilterMode="ValidChars" FilterType="Custom,Numbers" ValidChars="." TargetControlID="txtdOutstanding">
                                        </ACKT:FilteredTextBoxExtender>
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lbldJurisdictionBranch" runat="server" Text="Jurisdiction Branch"></asp:Label>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="ddldJurisdictionBranch" TabIndex="24" Width="155px" AutoPostBack="true"
                                            CssClass="DropWondStyle" runat="server" AppendDataBoundItems="true" OnSelectedIndexChanged="ddldJurisdictionBranch_SelectedIndexChanged">
                                            <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                                        </asp:DropDownList>
                                        <span style="color: Red">*</span>
                                    </td>
                                </tr>
                                <tr valign="top">
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lbldClaimAmount" runat="server" Text="Claim Amount"></asp:Label>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtdClaimAmount" TabIndex="18" Width="150px" CssClass="Text" runat="server"></asp:TextBox>
                                        <ACKT:FilteredTextBoxExtender ID="txtdClaimAmount_FilteredTextBoxExtender" runat="server"
                                            Enabled="True" FilterMode="ValidChars" FilterType="Custom,Numbers" ValidChars="."
                                            TargetControlID="txtdClaimAmount">
                                        </ACKT:FilteredTextBoxExtender>
                                        <asp:Label ID="lblClaimAmount" runat="server" Visible="false"></asp:Label>
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lblAssignAdvocate" runat="server" Text="Assign Advocate"></asp:Label>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="ddldAssignAdvocate" TabIndex="25" Width="155px" CssClass="DropWondStyle"
                                            runat="server" AppendDataBoundItems="true">
                                            <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                                        </asp:DropDownList>
                                        <span style="color: Red">*</span>
                                    </td>
                                </tr>
                                <tr valign="top">
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lbldDateOfFiling" runat="server" Text="Date Of Filing"></asp:Label>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td valign="top" class="td_Subtitle">
                                        <asp:TextBox ID="txtdDateOfFiling" TabIndex="19" Text="DD/MM/YYYY" CssClass="Text"
                                            runat="server"></asp:TextBox>
                                        <%-- <asp:Image ID="iDateOfFiling" ImageAlign="AbsMiddle" runat="server" ImageUrl="~/Images/cal.gif" />
                                        <ACKT:CalendarExtender ID="ceDateOfFiling" runat="server" Format="dd/MM/yyyy" TargetControlID="txtdDateOfFiling"
                                            PopupButtonID="iDateOfFiling">
                                        </ACKT:CalendarExtender>--%>
                                       <%-- <span style="color: Red">*</span>--%>
                                    </td>
                                </tr>
                                <tr valign="top">
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lbldNP" runat="server" Text="Nature of Proceeding"></asp:Label>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="ddldNP" Width="155px" TabIndex="20" CssClass="DropWondStyle"
                                            AutoPostBack="true" runat="server" AppendDataBoundItems="true" OnSelectedIndexChanged="ddldNP_SelectedIndexChanged">
                                            <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                                        </asp:DropDownList>
                                        <span style="color: Red">*</span>
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lbldCourtType" runat="server" Text="Court Type"></asp:Label>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="ddldCourtType" Width="155px" TabIndex="26" CssClass="DropWondStyle"
                                            AutoPostBack="true" runat="server" AppendDataBoundItems="true" OnSelectedIndexChanged="ddldCourtType_SelectedIndexChanged">
                                            <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                                        </asp:DropDownList>
                                        <span style="color: Red">*</span>
                                    </td>
                                </tr>
                                <tr valign="top">
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lbldCD" runat="server" Text="Case Description"></asp:Label>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="ddldCD" Width="155px" TabIndex="21" CssClass="DropWondStyle"
                                            AutoPostBack="true" runat="server" AppendDataBoundItems="true" OnSelectedIndexChanged="ddldCD_SelectedIndexChanged">
                                            <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                                        </asp:DropDownList>
                                        <span style="color: Red">*</span>
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lblCourtName" runat="server" Text="Court Name"></asp:Label>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="ddlCourtName" TabIndex="27" Width="300px" AutoPostBack="true"
                                            runat="server" AppendDataBoundItems="true" OnSelectedIndexChanged="ddlCourtName_SelectedIndexChanged"
                                            Font-Names="Verdana" Font-Size="9pt" Height="18px">
                                            <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                                        </asp:DropDownList>
                                        <span style="color: Red">*</span>
                                    </td>
                                </tr>
                                <tr valign="top">
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lbldAllegation" runat="server" Text="Allegation"></asp:Label>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="ddlAllegation" Width="155px" CssClass="DropWondStyle" AutoPostBack="true"
                                            runat="server" AppendDataBoundItems="true" OnSelectedIndexChanged="ddlAllegation_SelectedIndexChanged">
                                            <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                                        </asp:DropDownList>
                                        <span style="color: Red">*</span>
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lbldAddress" runat="server" Text="Address"></asp:Label>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtdAddress" Height="50px" TabIndex="28" Enabled="false" Width="150px"
                                            CssClass="Text" TextMode="MultiLine" runat="server"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr valign="top">
                                    <td class="td_Subtitle">
                                        <asp:Label ID="Label13" runat="server" Text=" Sub Allegation"></asp:Label>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="ddlSubAllegation" Width="155px" CssClass="DropWondStyle" AutoPostBack="true"
                                            runat="server" AppendDataBoundItems="true">
                                            <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                                        </asp:DropDownList>
                                        <span style="color: Red">*</span>
                                    </td>
                                    <td class="td_Subtitle">
                                        Case Owner <span style="color: Red; font-family: Verdana; font-size: 9pt">*</span>
                                    </td>
                                    <td class="td_Subtitle">
                                        :
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:TextBox ID="txtEntityID" Width="250px" Enabled="false" CssClass="Text" runat="server"></asp:TextBox>
                                        <asp:LinkButton ID="lnkSelect" Visible="false" OnClientClick="ResourcePopup(this); return false;"
                                            Text="Select" runat="server" />
                                        <asp:HiddenField ID="hdn_Code" runat="server" />
                                        <asp:HiddenField ID="hdn_Type" runat="server" />
                                    </td>
                                </tr>
                                <tr valign="top" runat="server" id="TRCancelContarct" visible="false">
                                    <td class="td_Subtitle">
                                        <asp:Label ID="Label18" runat="server" Text="Cancel Contarct"></asp:Label>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:CheckBox ID="ChkCancelContract" runat="server" Checked="false" />
                                    </td>
                                </tr>
                                <tr valign="top">
                                    <td class="td_Subtitle" colspan="3">
                                        <asp:Button ID="btnAdd" runat="server" Text="Add Allegation" CssClass="button" Width="100px"
                                            OnClick="btnAdd_Click" />
                                    </td>
                                </tr>
                                <tr>
                                    <td class="td_Subtitle" colspan="7">
                                        <asp:Label ID="lblAllegationExists" runat="server" Visible="false" ForeColor="Blue"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                            <table width="100%">
                                <tr>
                                    <td>
                                        <asp:UpdatePanel ID="UpnlAdd" runat="server">
                                            <ContentTemplate>
                                                <asp:GridView ID="gvAdd" runat="server" Font-Bold="false" AutoGenerateColumns="false"
                                                    Font-Size="9pt" Font-Names="Verdana" Width="90%">
                                                    <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878" />
                                                    <Columns>
                                                        <asp:TemplateField>
                                                            <HeaderTemplate>
                                                                <table width="90%">
                                                                    <tr>
                                                                        <%--<td align="left" width="5%">
                                                                            &nbsp;
                                                                        </td>--%>
                                                                        <td align="left" width="5%">
                                                                        </td>
                                                                        <td align="left" width="10%">
                                                                            SrNo
                                                                        </td>
                                                                        <td align="left" width="30%">
                                                                            Allegation
                                                                        </td>
                                                                        <td align="left" width="30%">
                                                                            Sub Allegation
                                                                        </td>
                                                                        <td align="left" width="15%">
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <table width="90%">
                                                                    <tr>
                                                                        <%--<td align="left" width="5%">
                                                                            <asp:LinkButton ID="lnkAppend" runat="server" CommandName="Show" CssClass="LinkButon"
                                                                                ForeColor="Blue" OnClick="lnkAppend_Click" Text='<%#Eval("SelectType") %>'></asp:LinkButton>
                                                                        </td>--%>
                                                                        <td align="left" width="5%">
                                                                        </td>
                                                                        <td align="left" width="10%">
                                                                            <%# Container.DataItemIndex + 1 %>
                                                                        </td>
                                                                        <td align="left" width="30%">
                                                                            <asp:Label ID="lblAllegation" runat="server" Text='<%#Eval("Allegation") %>'></asp:Label>
                                                                            <%--<asp:HiddenField ID="hdnAllegationSeq" Visible="false" runat="server" Value='<%#Eval("AllegationSeq") %>' />--%>
                                                                        </td>
                                                                        <td align="left" width="30%">
                                                                            <asp:Label ID="lblSubAllegation" runat="server" Text='<%#Eval("SubAllegation") %>'></asp:Label>
                                                                            <%--<asp:HiddenField ID="hdnSubAllegationSeq" Visible="false" runat="server" Value='<%#Eval("SubAllegationSeq") %>' />--%>
                                                                        </td>
                                                                        <td align="left" width="15%">
                                                                            <asp:LinkButton ID="lnkRemove" runat="server" OnClick="lnkRemove_Click">Remove</asp:LinkButton>
                                                                        </td>
                                                                    </tr>
                                                                </table>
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
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
    </table>
</asp:Content>
