<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/AkshPatal.Master" AutoEventWireup="true" Inherits="UI_ValidNoticeRequest" Codebehind="NoticeRequest_New.aspx.cs" %>
<%@ Register Src="~/UserControl/DynamicDropdownFilter.ascx" TagName="ddlFilter" TagPrefix="ddlFilter" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">
 <style type="text/css">
        .modalPopup
        {
            background-color: #696969;
            filter: alpha(opacity=40);
            opacity: 0.7;
            xindex: -1;
        }
    </style>
 <script language="javascript" type="text/javascript">
        function ConfirmationBox(msg) {
            var r = confirm(msg);
            if (r == true) {
                return true;
            }
            else {
                return false;
            }
        }

    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

<asp:UpdatePanel ID="upnlNoticeRequest" runat="server">
<ContentTemplate>
<div style=" font-size:14px; font-weight:bold; font-family:Verdana; text-align:center;  vertical-align:middle"><asp:Label ID="lblAppMsg" runat="server"></asp:Label><br /><br /> </div>
<asp:Panel ID="pSearch" Font-Bold="true" GroupingText="Request For Notice" Width="100%"
        runat="server">
        <table width="100%">
            <tr>
                <td style="width: 45%">
                    <table border="0" width="100%" style="font-weight: normal" cellpadding="2" cellspacing="2" >
                        <tr>
                            <td align="left" class="tdTital">
                                <asp:Label ID="Label4" runat="server" Text="Notice Type" CssClass="Label"></asp:Label>
                            </td>
                            <td>
                                :
                            </td>
                            <td class="tdcontaint">
                                <asp:DropDownList ID="ddltype" runat="server" Width="200px" AutoPostBack="true" Enabled="false" >
                                   <asp:ListItem Selected="True"  Text="Recall" Value="Recall"></asp:ListItem>
                                    <%--<asp:ListItem Text="Demand" Value="Demand"></asp:ListItem>--%>
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td align="left">
                                <asp:Label ID="lblSearchOption" runat="server" Text="Search" CssClass="Label"></asp:Label>
                            </td>
                            <td>
                                :
                            </td>
                            <td>
                                <asp:RadioButton ID="rdoBranchWise" runat="server" Text="Branch Wise" Checked="true"
                                    GroupName="Legal" OnCheckedChanged="SearchBy" AutoPostBack="true" />
                                <asp:RadioButton ID="rdoContractWise" runat="server" Text="Contract Wise" GroupName="Legal"
                                    OnCheckedChanged="SearchBy" AutoPostBack="true" />
                            </td>
                        </tr>
                        <tr id="trBranchWisr" visible="true" runat="server">
                            <td colspan="2">
                            </td>
                            <td>
                                <ddlFilter:ddlFilter ID="DDLFilter" runat="server" />
                            </td>
                        </tr>
                        <tr id="trContractWise" visible="false" runat="server">
                            <td align="left" class="tdTital">
                                <asp:Label ID="lblContract" runat="server" Text="Contract" CssClass="Label"></asp:Label>
                            </td>
                            <td>
                                :
                            </td>
                            <td class="tdcontaint">
                            <span style=" font-size:small"> Enter single contract no or comma separate</span>
                                <asp:TextBox ID="txtcontract" Height="25px" runat="server" Width="350px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr><td colspan="3">&nbsp;</td></tr>
                        <tr>
                            <td>
                                &nbsp;
                            </td>
                            <td>
                                &nbsp;
                            </td>
                            <td>
                                <asp:Button runat="server" ID="btnGetDetails" 
                                    Text="Get Details" OnClick="btnGetDetails_Click" CssClass="Button small  orange" />
                                    &nbsp;&nbsp;
                                     <asp:Button runat="server" ID="BtnReset" 
                                    Text="Reset"  CssClass="Button small  orange" onclick="BtnReset_Click" />
                            </td>
                        </tr>
                    </table>
                </td>
                <td  valign="top" style="width: 50%">
                    <p style=" font-size:smaller">
                        Existing Recall Notice Conditions<br />
                        1. The contract should not be already litigated.<br />
                        2. Contract should be 6 ageing and above.<br />
                        3. Pin code of borrower should be a valid pin code.<br />
                        4. Pin code of guarantor should be a valid pin code.<br />
                        5. Status of contracts should be L / U only.<br />
                        6. Engine/chassis/registration number should be there(at least one should be there).<br />
                        7.The contract should not be gold loan<br />
                    </p>
                </td>
            </tr>
        </table>
        <br />
        <table border="0" style="width: 100%; font-weight: normal">
            <tr>
                <td align="left">
                    <ajax:TabContainer ID="TabContainer1" runat="server" Width="100%" ActiveTabIndex="1"
                        Font-Size="14px" Font-Bold="true">
                        <ajax:TabPanel ID="TabPnlValid" runat="server">
                            <HeaderTemplate>
                                Valid Contract</HeaderTemplate>
                            <ContentTemplate>
                                <div style="width: 100%;">
                                    <table>
                                        <tr id="tr_valid" runat="server" visible="False">
                                            <td id="Td1" runat="server">
                                                <asp:Button ID="BtnSelectContract" runat="server" Text="Select" CssClass="small button orange"
                                                    OnClick="BtnSelectContract_Click" />&nbsp;&nbsp;
                                            </td>
                                            <td id="Td2" runat="server">
                                                <asp:DropDownList ID="ddlValidExportType" runat="server" AutoPostBack="True">
                                                    <asp:ListItem Value="xlsx" Text="xlsx"></asp:ListItem>
                                                    <asp:ListItem Value="xls" Text="xls"></asp:ListItem>
                                                    <asp:ListItem Value="txt" Text="Text"></asp:ListItem>
                                                    <asp:ListItem Value="TSV" Text="TSV"></asp:ListItem>
                                                    <asp:ListItem Value="CSV" Text="CSV"></asp:ListItem>
                                                </asp:DropDownList>
                                                &nbsp;&nbsp;
                                            </td>
                                            <td id="Td3" runat="server">
                                                <asp:Button ID="BtnValidDownload" runat="server" Text="Download" CssClass="Button orange"
                                                    OnClick="BtnValidDownload_Click"  />&nbsp;&nbsp;
                                            </td>
                                            <td id="Td4" runat="server">
                                                <asp:TextBox ID="txtSearch" runat="server"></asp:TextBox>&nbsp;&nbsp;
                                            </td>
                                            <td id="Td5" runat="server">
                                                <asp:Button ID="BtnSearch" runat="server" Text="Search Contract No" CssClass="Button orange "
                                                    OnClick="BtnSearch_Click" />
                                            </td>
                                        </tr>
                                    </table>
                                    <div style="overflow: auto;">
                                    <br />
                                        <asp:GridView ID="gvContractDtl"  AutoGenerateColumns="False" Font-Size="10px" Font-Bold="False"
                                            runat="server"  DataKeyNames="NEW_HPANO" BackColor="White" 
                                            BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3">
                                            <Columns>
                                                <asp:TemplateField>
                                                    <HeaderTemplate>
                                                        <asp:CheckBox ID="chkHead" runat="server" AutoPostBack="True" OnCheckedChanged="chkHead_CheckedChanged"
                                                            Text="ALL" /></HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chk" runat="server" /></ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Contract No">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblContractNo" runat="server" Text='<%#Eval("NEW_HPANO") %>'></asp:Label></ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Date" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblhpa_date" runat="server" Text='<%#Eval("hpa_date") %>'></asp:Label></ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Branch Code" Visible="False">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblBranch" runat="server" Text='<%#Eval("branch") %>'></asp:Label></ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="State" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblStateDes" runat="server" Text='<%#Eval("state_des") %>'></asp:Label></ItemTemplate>
                                                    <ItemStyle Wrap="False" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Branch Name">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblBranchName" runat="server" Text='<%#Eval("brndes") %>'></asp:Label></ItemTemplate>
                                                    <ItemStyle Wrap="False" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="AGE">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblAGE" runat="server" Text='<%#Eval("AGE") %>'></asp:Label></ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="PinCode">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblPinCode" runat="server" Text='<%#Eval("pin_code") %>'></asp:Label></ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Gur PinCode">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblguPinCode" runat="server" Text='<%#Eval("gu_Pincode") %>'></asp:Label></ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Engine No">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblengno" runat="server" Text='<%#Eval("engno") %>'></asp:Label></ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Chasis No">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblchsno" runat="server" Text='<%#Eval("chsno") %>'></asp:Label></ItemTemplate>
                                                    <ItemStyle Wrap="False" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Reg No">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblREGNO" runat="server" Text='<%#Eval("REGNO") %>'></asp:Label></ItemTemplate>
                                                    <ItemStyle Wrap="False" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Status">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblstatus" runat="server" Text='<%#Eval("status") %>'></asp:Label></ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Outstanding">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbloutstand" runat="server" Text='<%#Eval("outstand") %>'></asp:Label></ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Product">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblProduct" runat="server" Text='<%#Eval("Product") %>'></asp:Label></ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Asset_Desc">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblAssetDesc" runat="server" Text='<%#Eval("Asset_desc") %>'></asp:Label></ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                            <EmptyDataTemplate>
                                                <div style="text-align: center; font-size: 14px; font-weight: bold; color: Red">
                                                    No Data Found.</div>
                                            </EmptyDataTemplate>
                                            <FooterStyle BackColor="White" ForeColor="#000066" />
                                            <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" HorizontalAlign="Center" />
                                            <PagerStyle BackColor="White" ForeColor="#000066"  />
                                            <RowStyle ForeColor="#000066"  HorizontalAlign="Center" />
                                            <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                                            <SortedAscendingCellStyle BackColor="#F1F1F1" HorizontalAlign="Center" />
                                            <SortedAscendingHeaderStyle BackColor="#007DBB" HorizontalAlign="Center" />
                                            <SortedDescendingCellStyle BackColor="#CAC9C9" HorizontalAlign="Center" />
                                            <SortedDescendingHeaderStyle BackColor="#00547E" HorizontalAlign="Center" />
                                        </asp:GridView>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </ajax:TabPanel>
                        <ajax:TabPanel ID="TabPnlSelect" runat="server">
                            <HeaderTemplate>
                                Selected Contract</HeaderTemplate>
                            <ContentTemplate>
                                <div style="width: 100%;">
                                    <table width="100%">
                                        <tr id="tr_Selected" runat="server" visible="False">
                                            <td id="Td6" runat="server">
                                                <asp:Button ID="BtnSubmit" runat="server" Text="Submit Contract" CssClass="Button orange "
                                                    OnClientClick="return ConfirmationBox('Are you sure you want to request selected contracts?');" OnClick="BtnSubmit_Click" />
                                            </td>
                                        </tr>
                                    </table>
                                    <div style="overflow: auto;">
                                    <br />
                                        <asp:GridView ID="gvContractDt2" AutoGenerateColumns="False" Font-Size="10px" Font-Bold="False"
                                            runat="server"  DataKeyNames="NEW_HPANO" 
                                            OnRowCommand="gvContractDt2_RowCommand" BackColor="White" 
                                            BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3">
                                            <Columns>
                                                <asp:ButtonField ButtonType="Image" CommandName="Remove" ImageUrl="~/Images/close.png"
                                                    HeaderText="Remove">
                                                    <ItemStyle HorizontalAlign="Center" />
                                                </asp:ButtonField>
                                                <asp:TemplateField HeaderText="Contract No">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblContractNo" runat="server" Text='<%#Eval("NEW_HPANO") %>'></asp:Label></ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Date" Visible="False">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblhpa_date" runat="server" Text='<%#Eval("hpa_date") %>'></asp:Label></ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Branch Code" Visible="False">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblBranch" runat="server" Text='<%#Eval("branch") %>'></asp:Label></ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Branch Name">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblBranchName" runat="server" Text='<%#Eval("brndes") %>'></asp:Label></ItemTemplate>
                                                    <ItemStyle Wrap="False" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="State" Visible="False">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblStateDes" runat="server" Text='<%#Eval("state_des") %>'></asp:Label></ItemTemplate>
                                                    <ItemStyle Wrap="False" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="AGE">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblAGE" runat="server" Text='<%#Eval("AGE") %>'></asp:Label></ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="PinCode">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblPinCode" runat="server" Text='<%#Eval("pin_code") %>'></asp:Label></ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Gur PinCode">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblguPinCode" runat="server" Text='<%#Eval("gu_Pincode") %>'></asp:Label></ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Engine No">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblengno" runat="server" Text='<%#Eval("engno") %>'></asp:Label></ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Chasis No">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblchsno" runat="server" Text='<%#Eval("chsno") %>'></asp:Label></ItemTemplate>
                                                    <ItemStyle Wrap="False" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Reg No">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblREGNO" runat="server" Text='<%#Eval("REGNO") %>'></asp:Label></ItemTemplate>
                                                    <ItemStyle Wrap="False" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Status">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblstatus" runat="server" Text='<%#Eval("status") %>'></asp:Label></ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Outstanding">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbloutstand" runat="server" Text='<%#Eval("outstand") %>'></asp:Label></ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Product">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblProduct" runat="server" Text='<%#Eval("Product") %>'></asp:Label></ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Asset_Desc">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblAssetDesc" runat="server" Text='<%#Eval("Asset_desc") %>'></asp:Label></ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                            <FooterStyle BackColor="White" ForeColor="#000066" />
                                            <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                                            <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                                            <RowStyle ForeColor="#000066" />
                                            <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                                            <SortedAscendingCellStyle BackColor="#F1F1F1" />
                                            <SortedAscendingHeaderStyle BackColor="#007DBB" />
                                            <SortedDescendingCellStyle BackColor="#CAC9C9" />
                                            <SortedDescendingHeaderStyle BackColor="#00547E" />
                                        </asp:GridView>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </ajax:TabPanel>
                        <ajax:TabPanel ID="TabPnlInvalid" runat="server">
                            <HeaderTemplate>
                                InValid Contract</HeaderTemplate>
                            <ContentTemplate>
                                <div style="width: 100%;">
                                    <table>
                                        <tr id="tr_Invalid" runat="server" visible="False">
                                            <td id="Td7" runat="server">
                                                <asp:DropDownList ID="ddlInValidExportType" runat="server" AutoPostBack="True">
                                                    <asp:ListItem Value="xlsx" Text="xlsx"></asp:ListItem>
                                                    <asp:ListItem Value="xls" Text="xls"></asp:ListItem>
                                                    <asp:ListItem Value="txt" Text="Text"></asp:ListItem>
                                                    <asp:ListItem Value="TSV" Text="TSV"></asp:ListItem>
                                                    <asp:ListItem Value="CSV" Text="CSV"></asp:ListItem>
                                                </asp:DropDownList>
                                                &nbsp;&nbsp;
                                            </td>
                                            <td id="Td8" runat="server">
                                                <asp:Button ID="btnInvalidDownload" runat="server" Text="Download" CssClass="Button small orange"
                                                    OnClick="btnInvalidDownload_Click" />
                                            </td>
                                        </tr>
                                    </table>
                                    <div style="overflow: auto;">
                                    <br />
                                        <asp:GridView ID="GV_Invalid" AutoGenerateColumns="False" Font-Size="10px" Font-Bold="False"
                                            runat="server"  DataKeyNames="NEW_HPANO" BackColor="White" 
                                            BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Contract No">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblContractNo" runat="server" Text='<%#Eval("NEW_HPANO") %>'></asp:Label></ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Date" Visible="False">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblhpa_date" runat="server" Text='<%#Eval("hpa_date") %>'></asp:Label></ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Branch Code" Visible="False">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblBranch" runat="server" Text='<%#Eval("branch") %>'></asp:Label></ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="State" Visible="False">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblStateDes" runat="server" Text='<%#Eval("state_des") %>'></asp:Label></ItemTemplate>
                                                    <ItemStyle Wrap="False" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Branch Name">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblBranchName" runat="server" Text='<%#Eval("brndes") %>'></asp:Label></ItemTemplate>
                                                    <ItemStyle Wrap="False" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="REMARKS">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblRemark" runat="server" Text='<%#Eval("REMARKS") %>'></asp:Label></ItemTemplate>
                                                    <ItemStyle Wrap="False" />
                                                </asp:TemplateField>
                                            </Columns>
                                            <EmptyDataTemplate>
                                                <div style="text-align: center; font-size: 14px; font-weight: bold; color: Red">
                                                    No Data Found.</div>
                                            </EmptyDataTemplate>
                                            <FooterStyle BackColor="White" ForeColor="#000066" />
                                            <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                                            <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                                            <RowStyle ForeColor="#000066" />
                                            <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                                            <SortedAscendingCellStyle BackColor="#F1F1F1" />
                                            <SortedAscendingHeaderStyle BackColor="#007DBB" />
                                            <SortedDescendingCellStyle BackColor="#CAC9C9" />
                                            <SortedDescendingHeaderStyle BackColor="#00547E" />
                                        </asp:GridView>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </ajax:TabPanel>
                    </ajax:TabContainer>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:HiddenField ID="hfSearchBy" runat="server" />
                </td>
            </tr>
        </table>
    </asp:Panel>
</ContentTemplate>
</asp:UpdatePanel>
   <div id="divProgress">
            <asp:UpdateProgress ID="UpdateProgress1" runat="server">
                <ProgressTemplate>
                    <div style="border: 5px solid gray; width: 250px; height: 70px; background-color: White">
                        <center style="vertical-align: middle">
                         <br />
                          <img alt="" src="../Images/Process.gif" />
                            <br />
                            Please wait while processing...
                        </center>
                    </div>
                </ProgressTemplate>
            </asp:UpdateProgress>
            <ajax:ModalPopupExtender ID="modalPopup" runat="server" TargetControlID="UpdateProgress1"
                PopupControlID="UpdateProgress1" BackgroundCssClass="modalPopup" />
        </div>
   <script type="text/javascript">
            var prm = Sys.WebForms.PageRequestManager.getInstance();
            //Raised before processing of an asynchronous postback starts and the postback request is sent to the server.
            prm.add_beginRequest(BeginRequestHandler);
            // Raised after an asynchronous postback is finished and control has been returned to the browser.
            prm.add_endRequest(EndRequestHandler);
            function BeginRequestHandler(sender, args) {
                //Shows the modal popup - the update progress
                var popup = $find('<%= modalPopup.ClientID %>');
                if (popup != null) {
                    popup.show();
                }
            }

            function EndRequestHandler(sender, args) {
                //Hide the modal popup - the update progress
                var popup = $find('<%= modalPopup.ClientID %>');
                if (popup != null) {
                    popup.hide();
                }
            }
        </script>

</asp:Content>
