<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/AkshPatal.Master" AutoEventWireup="true"
    CodeBehind="HearingUpdates.aspx.cs" Inherits="AkshPatal.Transaction.CaseTracking.HearingUpdates" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <script src="../../../j/jquery.min.js" type="text/javascript"></script>
    <link href="../../CSS/Styles.css" rel="stylesheet" />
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
    <script type="text/javascript">
        function UploadFile(fileUpload) {
            if (fileUpload.value != '') {
                document.getElementById("<%=button1.ClientID %>").click();
            }
        }
    </script>
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <table width="100%">
        <tr>
            <td>
                <asp:Panel ID="pHeader" runat="server" CssClass="Pannel" GroupingText="Case Details" Visible="false">
                    <table width="100%">
                        <asp:HiddenField ID="txtHeaderId" Value='' runat="server" />
                        <tr runat="server" id="tr_JruBranch">
                            <td width="5px"></td>
                            <td valign="top" align="left" class="td_Subtitle" width="20%">Jurisdiction Branch
                            </td>
                            <td valign="top" align="left" width="5px">:
                            </td>
                            <td valign="top">
                                <asp:DropDownList ID="ddlhuJuridic_Branch" TabIndex="1" runat="server" Width="130px"
                                    AppendDataBoundItems="true" CssClass="DropWondStyle">
                                    <asp:ListItem Value="0" Text="--Select--"></asp:ListItem>
                                </asp:DropDownList>
                            </td>
                            <td valign="top" align="left" class="td_Subtitle" width="20%"></td>
                            <td valign="top" align="left" width="5px"></td>
                            <td valign="top"></td>
                        </tr>
                        <tr valign="top">
                            <td>
                                <%-- <asp:CheckBox ID="chkSearch" runat="server"  AutoPostBack="true"
                                    oncheckedchanged="chkSearch_CheckedChanged" />--%>
                            </td>
                            <td valign="top" align="left" class="td_Subtitle" width="20%">Search By
                            </td>
                            <td valign="top" align="left" width="5px">:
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
                            <td valign="top" align="left" class="td_Subtitle" width="20%">Search Text
                            </td>
                            <td valign="top" align="left" width="5px">:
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
                            <td valign="top" align="left" class="td_Subtitle">From Date
                            </td>
                            <td valign="top" align="left">:
                            </td>
                            <td valign="top" class="td_Subtitle">
                                <asp:TextBox ID="txthufrom" runat="server" Text="DD/MM/YYYY" TabIndex="5" Width="100px"
                                    CssClass="Cal_Text"></asp:TextBox>
                                <asp:Image ID="Image1" Width="15px" ImageAlign="AbsMiddle" runat="server" ImageUrl="~/Images/cal.gif" />
                                <ACKT:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txthufrom"
                                    PopupButtonID="Image1" Format="dd/MM/yyyy">
                                </ACKT:CalendarExtender>
                            </td>
                            <td valign="top" align="left" class="td_Subtitle">To Date
                            </td>
                            <td valign="top" align="left">:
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
                <asp:Panel ID="pDetail" Visible="false" CssClass="Pannel" runat="server" GroupingText="Hearing Details">
                    <table width="100%">
                        <tr>
                            <td valign="top" align="left" class="td_Subtitle" width="200PX">Court Case No.
                            </td>
                            <td valign="top" align="left" width="5px">:
                            </td>
                            <td valign="top" align="left" width="220PX">
                                <asp:TextBox ID="txtCourtCaseno" TabIndex="6" Enabled="false" Width="150px" CssClass="Text"
                                    runat="server">
                                            
                                                            
                                </asp:TextBox>
                            </td>
                            <td valign="top" align="left" class="td_Subtitle" width="200PX">System Case No.
                            </td>
                            <td valign="top" align="left" width="5px">:
                            </td>
                            <td valign="top" align="left" width="150PX">
                                <asp:TextBox ID="txtSysCaseno" CssClass="Text" Width="150px" TabIndex="7" runat="server"
                                    Enabled="false"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" align="left" class="td_Subtitle" width="200PX">Case Filed By
                            </td>
                            <td valign="top" align="left" width="5px">:
                            </td>
                            <td valign="top" align="left" width="220PX">
                                <asp:TextBox ID="txthuFiledBy" TabIndex="6" Enabled="false" Width="150px" CssClass="Text"
                                    runat="server">
                                            
                                                            
                                </asp:TextBox>
                            </td>
                            <td valign="top" align="left" class="td_Subtitle" width="200PX">Customer Name
                            </td>
                            <td valign="top" align="left" width="5px">:
                            </td>
                            <td valign="top" align="left" width="150PX">
                                <asp:TextBox ID="txthuCustName" CssClass="Text" Width="150px" TabIndex="7" runat="server"
                                    Enabled="false"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" align="left" class="td_Subtitle">Loan Amount
                            </td>
                            <td valign="top" align="left" width="5px">:
                            </td>
                            <td valign="top">
                                <asp:TextBox ID="txthuLoanAmt" TabIndex="8" Width="150px" runat="server" CssClass="Text"
                                    Enabled="false"></asp:TextBox>
                            </td>
                            <td valign="top" align="left" class="td_Subtitle">For Company
                            </td>
                            <td valign="top" align="left" width="5px">:
                            </td>
                            <td valign="top" align="left">
                                <asp:TextBox ID="txthuCompany" TabIndex="9" Width="150px" Enabled="false" CssClass="Text"
                                    runat="server">
                                            
                                                            
                                </asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" align="left" class="td_Subtitle">Contract Branch
                            </td>
                            <td valign="top" align="left" width="5px">:
                            </td>
                            <td valign="top" align="left">
                                <asp:TextBox ID="txthuConBranch" TabIndex="10" Width="150px" CssClass=" Text" runat="server"
                                    Enabled="false"></asp:TextBox>
                            </td>
                            <td valign="top" align="left" class="td_Subtitle">Contract Date
                            </td>
                            <td valign="top" align="left" width="5px">:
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
                            <td valign="top" align="left" class="td_Subtitle">Contract No
                            </td>
                            <td valign="top" align="left" width="5px">:
                            </td>
                            <td valign="top" align="left">
                                <asp:TextBox ID="TxthuConNo" Width="150px" TabIndex="12" Enabled="false" CssClass="Text"
                                    runat="server">
                                            
                                                            
                                </asp:TextBox>
                            </td>
                            <td valign="top" align="left" class="td_Subtitle">Outstanding
                            </td>
                            <td valign="top" align="left" width="5px">:
                            </td>
                            <td valign="top" align="left">
                                <asp:TextBox ID="txthuOutstnd" Width="150px" TabIndex="13" CssClass=" Text" runat="server"
                                    Enabled="false"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" align="left" class="td_Subtitle">Marketing Executive
                            </td>
                            <td valign="top" align="left" width="5px">:
                            </td>
                            <td valign="top">
                                <asp:TextBox ID="txthuMarkExe" runat="server" Width="150px" TabIndex="14" CssClass="Text"
                                    Enabled="false"></asp:TextBox>
                                <ACKT:CalendarExtender ID="CalendarExtender4" runat="server" TargetControlID="txthuMarkExe"
                                    Format="dd/MM/yyyy">
                                </ACKT:CalendarExtender>
                            </td>
                            <td valign="top" align="left" class="td_Subtitle">Proceeding Name
                            </td>
                            <td valign="top" align="left" width="5px">:
                            </td>
                            <td valign="top">
                                <asp:TextBox ID="txthuprocname" TabIndex="15" Width="150px" Enabled="false" CssClass="Text"
                                    runat="server">
                                            
                                                            
                                </asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" class="td_Subtitle" valign="top">Assest Description
                            </td>
                            <td align="left" valign="top" width="5px">:
                            </td>
                            <td valign="top">
                                <asp:TextBox ID="txthuAssest" TabIndex="16" Width="150px" runat="server" CssClass=" Text"
                                    Enabled="false"></asp:TextBox>
                            </td>
                            <td align="left" class="td_Subtitle" valign="top">NPA Indicator
                            </td>
                            <td align="left" valign="top" width="5px">:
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
                            <td valign="top" align="left" class="td_Subtitle">Previous Hearing Date
                            </td>
                            <td valign="top" align="left" width="5px">:
                            </td>
                            <td valign="top">
                                <asp:TextBox ID="txthuprehdate" TabIndex="18" Width="150px" Enabled="false" CssClass="Text"
                                    runat="server">                        
                                </asp:TextBox>
                                <ACKT:CalendarExtender ID="CalendarExtender7" runat="server" TargetControlID="txthuprehdate"
                                    Format="dd/MM/yyyy">
                                </ACKT:CalendarExtender>
                            </td>
                            <td valign="top" align="left" class="td_Subtitle">Customer Cell No
                            </td>
                            <td valign="top" align="left" width="5px">:
                            </td>
                            <td valign="top">
                                <asp:TextBox ID="txthuCustCell" TabIndex="19" Width="150px" CssClass=" Text" runat="server"
                                    Enabled="false"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" align="left" class="td_Subtitle">Customer LandLine
                            </td>
                            <td valign="top" align="left" width="5px">:
                            </td>
                            <td valign="top">
                                <asp:TextBox ID="txthuCustLandline" TabIndex="20" Width="150px" runat="server" CssClass="Text"
                                    Enabled="false"></asp:TextBox>
                                <ACKT:CalendarExtender ID="CalendarExtender6" runat="server" TargetControlID="txthuCustLandline"
                                    Format="dd/MM/yyyy">
                                </ACKT:CalendarExtender>
                            </td>
                            <td valign="top" align="left" class="td_Subtitle">Hearing Ref. No.
                            </td>
                            <td valign="top" align="left" width="5px">:
                            </td>
                            <td valign="top">
                                <asp:TextBox ID="lblhuhrno" runat="server" Width="150px" TabIndex="22" CssClass="Text"
                                    Enabled="false"></asp:TextBox>
                                <%-- <asp:Label ID="lblhuhrno" CssClass="Text" runat="server" ></asp:Label>--%>
                            </td>
                        </tr>
                        <tr>

                            <td valign="top" align="left" class="td_Subtitle">Next Hearing Date
                            </td>
                            <td valign="top" align="left" width="5px">:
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
                            <asp:Label Visible="false" ID="lblCaseStage" CssClass="Text" runat="server"></asp:Label>
                            <%--<span style="color: Red">*</span>--%>
                            <%--</td>--%>
                            <td valign="top" align="left" class="td_Subtitle" width="15%">Proceeding Remark
                            </td>
                            <td valign="top" align="left" width="5px">:
                            </td>
                            <td valign="top" align="left" colspan="3">
                                <asp:TextBox ID="txthuremark" runat="server" TabIndex="26" TextMode="MultiLine" Height="50px"
                                    Width="180px" CssClass="Text"></asp:TextBox>
                            </td>
                        </tr>

                        <tr>
                            <td valign="top" align="left" class="td_Subtitle" width="15%">Requsition Remark
                            </td>
                            <td valign="top" align="left" width="5px">:
                            </td>
                            <td>
                                <asp:TextBox ID="txtRequsitionRemark" runat="server" TabIndex="26" TextMode="MultiLine" Height="50px"
                                    Width="180px" CssClass="Text"></asp:TextBox>
                            </td>
                            <td valign="top" align="left" class="td_Subtitle " width="15%" id="rem" runat="server">Reviewer Remark
                            </td>
                            <td valign="top" align="left" width="5px" id="rem2" runat="server">:
                            </td>
                            <td valign="top" align="left" colspan="3" id="rem1" runat="server">
                                <asp:TextBox ID="txtReviewerRemark" runat="server" TabIndex="26" TextMode="MultiLine" Height="50px"
                                    Width="180px" CssClass="Text"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>

                            <td valign="top" align="left" width="5px"></td>

                        </tr>
                        <tr runat="server" id="Tr1">
                            <td valign="top" align="left" class="td_Subtitle">Document Type
                            </td>
                            <td valign="top" align="left" width="5px">:
                            </td>
                            <td valign="top" class="td_Subtitle"><asp:DropDownList ID="ddlDocType" Width="155px" runat="server" AutoPostBack="true"
                                AppendDataBoundItems="true" CssClass="DropWondStyle">
                                <asp:ListItem Text="Please select" Value="0"></asp:ListItem>
                            </asp:DropDownList>
                            </td>
                            <td align="left" width="5px" valign="top"></td>
                        </tr>
                        <tr runat="server" id="fileHide">
                            <td valign="top" align="left" class="td_Subtitle">Upload File
                            </td>
                            <td valign="top" align="left" width="5px">:
                            </td>
                            <td valign="top" class="td_Subtitle">
                                <asp:FileUpload ID="fileupload" runat="server" multiple="multiple" />

                                <asp:Button ID="button1" runat="server" Text="upload" OnClick="button1_Click" Width="82px" Style="display: none" />

                            </td>
                            <td align="left" width="5px" valign="top"></td>





                        </tr>
                    </table>

                    <asp:UpdatePanel ID="up1" runat="server">
                        <ContentTemplate>
                            <asp:Panel ID="Panel1" runat="server" CssClass="Pannel" GroupingText="Uploaded Files" Visible="false">
                                <asp:GridView ID="GridView" Font-Bold="false" EmptyDataText="No Data Found" AutoGenerateColumns="false" Font-Size="9pt"
                                    CssClass="GridStyle" runat="server" Width="50%">
                                    <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878 "></HeaderStyle>
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sr.No">
                                            <ItemTemplate>
                                                <%#Container.DataItemIndex+1 %>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="FileName" HeaderText="File Name" />

                                        <asp:TemplateField ItemStyle-HorizontalAlign="Center">

                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkDelete" runat="server" Text="Remove" OnClick="DeleteFile"
                                                    CommandArgument='<%# Eval("FileName") %>'></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </asp:Panel>

                        </ContentTemplate>
                    </asp:UpdatePanel>
                 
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
                                    Width="100%" ID="gvData" AutoGenerateColumns="false" CssClass="GridStyle" OnRowCommand="gvData_RowCommand">
                                    <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878 "></HeaderStyle>
                                    <Columns>
                                        <asp:TemplateField HeaderText="SrNo">
                                            <ItemTemplate>
                                                <%# Container.DataItemIndex + 1 %>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Case Number">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPrevHearingDate" runat="server" Text='<%#Eval("SysCaseNo") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Court Case No">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCasestage" runat="server" Text='<%#Eval("CourtCaseNo") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Description">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSubCaseStage" runat="server" Text='<%#Eval("Description") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Next Hearing Date" ItemStyle-Wrap="true">
                                            <ItemTemplate>
                                                <asp:Label  runat="server" Text='<%#Eval("Next_Hearing_Date") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Doc Type" ItemStyle-Wrap="true">
                                            <ItemTemplate>
                                                <asp:Label  runat="server" Text='<%#Eval("F_DocTypeName") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Uploaded Files">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lbtnaction" runat="server" Enabled='<%# Eval("FileName").ToString() == "" ? false : true %>' CommandArgument='<%# Eval("FileName")  %>' CssClass="LinkButton" CommandName="View"><%# Eval("FileName")  %></asp:LinkButton>
                                                <asp:HiddenField ID="DocFilePath" Value='<%#Eval("f_Doc_Filepath") %>' runat="server" />
                                                 <asp:HiddenField ID="DocDMSID" Value='<%#Eval("f_Doc_DMS_Id") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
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
