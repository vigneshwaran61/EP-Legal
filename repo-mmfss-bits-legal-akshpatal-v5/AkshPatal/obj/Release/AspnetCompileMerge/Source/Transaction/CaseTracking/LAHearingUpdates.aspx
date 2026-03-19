<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/AkshPatal.Master" AutoEventWireup="true"
    CodeBehind="LAHearingUpdates.aspx.cs" Inherits="AkshPatal.Transaction.CaseTracking.LAHearingUpdates" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <script type="text/javascript">

        function start() {
            var t = document.getElementById("<%=gvhuCaseData.ClientID%>");
            if (t != null) {
                var t2 = t.cloneNode(true)

                for (i = t2.rows.length - 1; i > 0; i--)
                    t2.deleteRow(i)
                t.deleteRow(0)
                a.appendChild(t2)
            }
        }
        window.onload = start
       
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <table width="750px">
        <tr>
            <td>
                <asp:Panel ID="pHeader" runat="server" CssClass="Pannel" GroupingText="Case Details">
                    <table width="100%">
                        <tr runat="server" id="tr_JruBranch">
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
                                    AppendDataBoundItems="true" CssClass="DropWondStyle">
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
                                Search By
                            </td>
                            <td valign="top" align="left" width="5px">
                                :
                            </td>
                            <td valign="top">
                                <asp:DropDownList ID="ddlSearchBY" TabIndex="1" runat="server" Width="130px" AutoPostBack="true"
                                    AppendDataBoundItems="true" CssClass="DropWondStyle" OnSelectedIndexChanged="ddlSearchBY_SelectedIndexChanged">
                                    <asp:ListItem Value="0" Text="--Select--"></asp:ListItem>
                                    <asp:ListItem Value="1" Text="Contract Number"></asp:ListItem>
                                    <asp:ListItem Value="2" Text="Court Case Number"></asp:ListItem>
                                    <asp:ListItem Value="3" Text="System Case Number"></asp:ListItem>
                                </asp:DropDownList>
                            </td>
                            <td valign="top" align="left" class="td_Subtitle" width="20%">
                                Search Text
                            </td>
                            <td valign="top" align="left" width="5px">
                                :
                            </td>
                            <td valign="top">
                                <asp:TextBox ID="txtSearch" Enabled="false" runat="server" CssClass="Text" AutoComplete="Off"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <%--      <asp:CheckBox ID="chkDate" runat="server" AutoPostBack="true"
                                    oncheckedchanged="chkDate_CheckedChanged" />--%>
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
                        </tr>
                        <tr>
                            <td colspan="8" align="right">
                                <asp:Button ID="btnhusearch" runat="server" Text="Search" CssClass="button" OnClick="btnhusearch_Click" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </td>
        </tr>
        <tr>
            <td>
                <asp:Panel runat="server" CssClass="Pannel" Visible="false" ID="pGrid" Width="100%"
                    GroupingText="Contract Information">
                    <table width="100%">
                        <tr>
                            <td>
                                <div id="a" style="width: 100%">
                                </div>
                                <%-- <div style="width: 100%; height: 100px; overflow: auto;">--%>
                                <div style="width: 100%">
                                    <asp:GridView ID="gvhuCaseData" Font-Bold="false" EmptyDataText="No Data Found" AutoGenerateColumns="false"
                                        CssClass="GridStyle" runat="server" Width="100%">
                                        <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878 "></HeaderStyle>
                                        <Columns>
                                            <asp:TemplateField HeaderText="CaseNo">
                                                <ItemTemplate>
                                                    <asp:LinkButton runat="server" ID="gvbtnSelect" OnClick="gvbtnSelect_click" CssClass="txthypperBlue">
                                                        <asp:Label ID="lblSysCaseNo" runat="server" Text='<%# Bind("Code") %>'></asp:Label>
                                                    </asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <%-- <asp:BoundField DataField="SysCaseNo" HeaderText="CaseNo" ReadOnly="true" Visible="false" />--%>
                                            <asp:BoundField DataField="CustName" HeaderText="CustomerName" ReadOnly="true" />
                                            <asp:BoundField DataField="ContractNo" HeaderText="ContractNo" ReadOnly="true" />
                                        </Columns>
                                    </asp:GridView>
                                </div>
                                <%--</div>--%>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </td>
        </tr>
        <tr>
            <td>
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
            </td>
        </tr>
        <tr>
            <td>
                <asp:Panel ID="pDetail" Visible="false" CssClass="Pannel" runat="server" GroupingText="Hearing Details">
                    <table width="100%">
                        <tr>
                            <td valign="top" align="left" class="td_Subtitle" width="200PX">
                                Court Case No.
                            </td>
                            <td valign="top" align="left" width="5px">
                                :
                            </td>
                            <td valign="top" align="left" width="220PX">
                                <asp:TextBox ID="txtCourtCaseno" TabIndex="6" Enabled="false" Width="150px" CssClass="Text"
                                    runat="server">
                                            
                                                            
                                </asp:TextBox>
                            </td>
                            <td valign="top" align="left" class="td_Subtitle" width="200PX">
                                System Case No.
                            </td>
                            <td valign="top" align="left" width="5px">
                                :
                            </td>
                            <td valign="top" align="left" width="150PX">
                                <asp:TextBox ID="txtSysCaseno" CssClass="Text" Width="150px" TabIndex="7" runat="server"
                                    Enabled="false"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" align="left" class="td_Subtitle" width="200PX">
                                Case Filed By
                            </td>
                            <td valign="top" align="left" width="5px">
                                :
                            </td>
                            <td valign="top" align="left" width="220PX">
                                <asp:TextBox ID="txthuFiledBy" TabIndex="6" Enabled="false" Width="150px" CssClass="Text"
                                    runat="server">
                                            
                                                            
                                </asp:TextBox>
                            </td>
                            <td valign="top" align="left" class="td_Subtitle" width="200PX">
                                Customer Name
                            </td>
                            <td valign="top" align="left" width="5px">
                                :
                            </td>
                            <td valign="top" align="left" width="150PX">
                                <asp:TextBox ID="txthuCustName" CssClass="Text" Width="150px" TabIndex="7" runat="server"
                                    Enabled="false"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" align="left" class="td_Subtitle">
                                Loan Amount
                            </td>
                            <td valign="top" align="left" width="5px">
                                :
                            </td>
                            <td valign="top">
                                <asp:TextBox ID="txthuLoanAmt" TabIndex="8" Width="150px" runat="server" CssClass="Text"
                                    Enabled="false"></asp:TextBox>
                            </td>
                            <td valign="top" align="left" class="td_Subtitle">
                                For Company
                            </td>
                            <td valign="top" align="left" width="5px">
                                :
                            </td>
                            <td valign="top" align="left">
                                <asp:TextBox ID="txthuCompany" TabIndex="9" Width="150px" Enabled="false" CssClass="Text"
                                    runat="server">
                                            
                                                            
                                </asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" align="left" class="td_Subtitle">
                                Contract Branch
                            </td>
                            <td valign="top" align="left" width="5px">
                                :
                            </td>
                            <td valign="top" align="left">
                                <asp:TextBox ID="txthuConBranch" TabIndex="10" Width="150px" CssClass=" Text" runat="server"
                                    Enabled="false"></asp:TextBox>
                            </td>
                            <td valign="top" align="left" class="td_Subtitle">
                                Contract Date
                            </td>
                            <td valign="top" align="left" width="5px">
                                :
                            </td>
                            <td valign="top">
                                <asp:TextBox ID="txthuConDt" runat="server" Width="150px" TabIndex="11" CssClass="Text"
                                    Enabled="false"></asp:TextBox>
                                <ACKT:CalendarExtender ID="CalendarExtender3" runat="server" TargetControlID="txthuConDt"
                                    Format="dd/MM/yyyy">
                                </ACKT:CalendarExtender>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" align="left" class="td_Subtitle">
                                Contract No
                            </td>
                            <td valign="top" align="left" width="5px">
                                :
                            </td>
                            <td valign="top" align="left">
                                <asp:TextBox ID="TxthuConNo" Width="150px" TabIndex="12" Enabled="false" CssClass="Text"
                                    runat="server">
                                            
                                                            
                                </asp:TextBox>
                            </td>
                            <td valign="top" align="left" class="td_Subtitle">
                                Outstanding
                            </td>
                            <td valign="top" align="left" width="5px">
                                :
                            </td>
                            <td valign="top" align="left">
                                <asp:TextBox ID="txthuOutstnd" Width="150px" TabIndex="13" CssClass=" Text" runat="server"
                                    Enabled="false"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" align="left" class="td_Subtitle">
                                Marketing Executive
                            </td>
                            <td valign="top" align="left" width="5px">
                                :
                            </td>
                            <td valign="top">
                                <asp:TextBox ID="txthuMarkExe" runat="server" Width="150px" TabIndex="14" CssClass="Text"
                                    Enabled="false"></asp:TextBox>
                                <ACKT:CalendarExtender ID="CalendarExtender4" runat="server" TargetControlID="txthuMarkExe"
                                    Format="dd/MM/yyyy">
                                </ACKT:CalendarExtender>
                            </td>
                            <td valign="top" align="left" class="td_Subtitle">
                                Proceeding Name
                            </td>
                            <td valign="top" align="left" width="5px">
                                :
                            </td>
                            <td valign="top">
                                <asp:TextBox ID="txthuprocname" TabIndex="15" Width="150px" Enabled="false" CssClass="Text"
                                    runat="server">
                                            
                                                            
                                </asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" class="td_Subtitle" valign="top">
                                Assest Description
                            </td>
                            <td align="left" valign="top" width="5px">
                                :
                            </td>
                            <td valign="top">
                                <asp:TextBox ID="txthuAssest" TabIndex="16" Width="150px" runat="server" CssClass=" Text"
                                    Enabled="false"></asp:TextBox>
                            </td>
                            <td align="left" class="td_Subtitle" valign="top">
                                NPA Indicator
                            </td>
                            <td align="left" valign="top" width="5px">
                                :
                            </td>
                            <td valign="top">
                                <asp:TextBox ID="txthuNPAIndi" TabIndex="17" Width="150px" runat="server" CssClass="Text"
                                    Enabled="false"></asp:TextBox>
                                <ACKT:CalendarExtender ID="CalendarExtender5" runat="server" Format="dd/MM/yyyy"
                                    TargetControlID="txthuNPAIndi">
                                </ACKT:CalendarExtender>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" align="left" class="td_Subtitle">
                                Previous Hearing Date
                            </td>
                            <td valign="top" align="left" width="5px">
                                :
                            </td>
                            <td valign="top">
                                <asp:TextBox ID="txthuprehdate" TabIndex="18" Width="150px" Enabled="false" CssClass="Text"
                                    runat="server">                        
                                </asp:TextBox>
                                <ACKT:CalendarExtender ID="CalendarExtender7" runat="server" TargetControlID="txthuprehdate"
                                    Format="dd/MM/yyyy">
                                </ACKT:CalendarExtender>
                            </td>
                            <td valign="top" align="left" class="td_Subtitle">
                                Customer Cell No
                            </td>
                            <td valign="top" align="left" width="5px">
                                :
                            </td>
                            <td valign="top">
                                <asp:TextBox ID="txthuCustCell" TabIndex="19" Width="150px" CssClass=" Text" runat="server"
                                    Enabled="false"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" align="left" class="td_Subtitle">
                                Customer LandLine
                            </td>
                            <td valign="top" align="left" width="5px">
                                :
                            </td>
                            <td valign="top">
                                <asp:TextBox ID="txthuCustLandline" TabIndex="20" Width="150px" runat="server" CssClass="Text"
                                    Enabled="false"></asp:TextBox>
                                <ACKT:CalendarExtender ID="CalendarExtender6" runat="server" TargetControlID="txthuCustLandline"
                                    Format="dd/MM/yyyy">
                                </ACKT:CalendarExtender>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" align="left" class="td_Subtitle">
                                Hearing Ref. No.
                            </td>
                            <td valign="top" align="left" width="5px">
                                :
                            </td>
                            <td valign="top">
                                <asp:TextBox ID="lblhuhrno" runat="server" Width="150px" TabIndex="22" CssClass="Text"
                                    Enabled="false"></asp:TextBox>
                                <%-- <asp:Label ID="lblhuhrno" CssClass="Text" runat="server" ></asp:Label>--%>
                            </td>
                            <td valign="top" align="left" class="td_Subtitle">
                                Next Hearing Date
                            </td>
                            <td valign="top" align="left" width="5px">
                                :
                            </td>
                            <td valign="top" class="td_Subtitle">
                                <asp:TextBox ID="txthunexthdate" TabIndex="23" CssClass="Cal_Text" Text="DD/MM/YYYY"
                                    runat="server"></asp:TextBox>
                                <asp:Image ID="Image3" Width="15px" ImageAlign="AbsMiddle" runat="server" ImageUrl="~/Images/cal.gif" />
                                <ACKT:CalendarExtender ID="CalendarExtender8" runat="server" TargetControlID="txthunexthdate"
                                    PopupButtonID="Image3" Format="dd/MM/yyyy">
                                </ACKT:CalendarExtender>
                                <span style="color: Red">*</span>
                            </td>
                            <td align="left" width="5px" valign="top">
                            </td>
                        </tr>
                        <tr>
                            <%--<td valign="top" align="left" class="td_Subtitle">
                                Court Case Stage
                            </td>
                            <td valign="top" align="left" width="5px">
                                :
                            </td>
                            <td valign="top" align="left">--%>
                            <%--<asp:DropDownList ID="ddlhuCotcasstg" Width="155px" runat="server" TabIndex="24"
                                    AutoPostBack="true" AppendDataBoundItems="true" CssClass="DropWondStyle" OnSelectedIndexChanged="ddlhuCotcasstg_SelectedIndexChanged">
                                    <asp:ListItem Text="Please select" Value="0"></asp:ListItem>
                                </asp:DropDownList>--%>
                            <asp:Label Visible="false" ID="lblCaseStage" CssClass="Text" runat="server"></asp:Label>
                            <%--<span style="color: Red">*</span>--%>
                            <%--</td>--%>
                            <td valign="top" align="left" class="td_Subtitle" width="15%">
                                Proceeding Remark
                            </td>
                            <td valign="top" align="left" width="5px">
                                :
                            </td>
                            <td valign="top" align="left" colspan="4">
                                <asp:TextBox ID="txthuremark" runat="server" TabIndex="26" TextMode="MultiLine" Height="78px"
                                    Width="272px" CssClass="Text"></asp:TextBox>
                            </td>
                        </tr>
                        <%--<tr>
                            <td valign="top" align="left" class="td_Subtitle">
                                Court Sub Case Stage
                            </td>
                            <td valign="top" align="left" width="5px">
                                :
                            </td>
                            <td valign="top" align="left">
                                <asp:DropDownList ID="ddlSubCaseStage" Width="155px" runat="server" AppendDataBoundItems="true"
                                    CssClass="DropWondStyle">
                                    <asp:ListItem Text="Please select" Value="0"></asp:ListItem>
                                </asp:DropDownList>
                                <asp:Label Visible="false" ID="lblSubCaseStage" CssClass="Text" runat="server"></asp:Label>
                                <span style="color: Red">*</span>
                            </td>
                            <td>
                                <asp:Button ID="btnAdd" runat="server" Text="Add Case Stage" CssClass="button" Width="110px"
                                    OnClick="btnAdd_Click" />
                            </td>
                        </tr>--%>
                    </table>
                    <%--<table width="100%">
                        <tr>
                            <td>
                                <asp:UpdatePanel ID="UpnlAdd" runat="server">
                                    <ContentTemplate>
                                        <asp:GridView ID="gvAdd" runat="server" AutoGenerateColumns="false" Font-Bold="false"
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
                                        </asp:GridView>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                    </table>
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
                                                                    <asp:Label ID="lblCasestage" runat="server" Text='<%#Eval("CaseStageName") %>'></asp:Label>
                                                                </td>
                                                                <td align="left" width="30%">
                                                                    <asp:Label ID="lblSubCaseStage" runat="server" Text='<%#Eval("SubCaseStageName") %>'></asp:Label>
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
                    </table>--%>
                </asp:Panel>
            </td>
        </tr>
        <tr>
            <td>
                <ACKT:CollapsiblePanelExtender ID="colPrevHearing" TargetControlID="pPrevHearing"
                    CollapseControlID="pPrevHeader" ExpandControlID="pPrevHeader" CollapsedText="Hide Previous Hearing Details"
                    ExpandedText="Show Previous Hearing Details" runat="server">
                </ACKT:CollapsiblePanelExtender>
                <asp:Panel ID="pPrevHeader" Visible="false" runat="server" CssClass="cpHeader">
                    <table>
                        <tr>
                            <td>
                                <asp:LinkButton ID="lnkbtnShowPrevHearing" Font-Size="9pt" ForeColor="Gray" Text="Show previous Hearing details"
                                    runat="server" OnClick="lnkbtnShowPrevHearing_Click"></asp:LinkButton>
                                <asp:Label ID="lblText" runat="server" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
                <asp:Panel runat="server" Visible="false" GroupingText="Previous Hearing Details"
                    CssClass="Pannel" ID="pPrevHearing">
                    <table width="100%">
                        <tr>
                            <td>
                                <asp:GridView runat="server" Font-Bold="false" EmptyDataText="No Data Found" EmptyDataRowStyle-Font-Size="9pt"
                                    EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataRowStyle-VerticalAlign="Middle"
                                    Width="100%" ID="gvData" AutoGenerateColumns="true" CssClass="GridStyle">
                                    <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878 "></HeaderStyle>
                                    <Columns>
                                    </Columns>
                                </asp:GridView>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </td>
        </tr>
    </table>
</asp:Content>
