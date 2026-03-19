<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/AkshPatal.Master" AutoEventWireup="true" Inherits="ConfirmContract" Codebehind="ConfirmContract_New.aspx.cs" %>

<%@ Register Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" TagPrefix="ajax" %>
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
    <asp:UpdatePanel ID="upnlNoticeConfirm" runat="server">
<ContentTemplate>
<div style=" font-size:14px; font-weight:bold; font-family:Verdana; text-align:center;  vertical-align:middle"><asp:Label ID="lblAppMsg" runat="server"></asp:Label><br /><br /> </div>
  <asp:Panel ID="pUpload" Font-Bold="true" GroupingText="Confirm Contract Detail" CssClass="Label"
        runat="server">
        <table cellpadding="5" style="font-weight: normal" width="50%" cellspacing="0" class="Text">
            <tr>
                <td class="Label">
                    Select Month :
                </td>
                <td>
                    <asp:DropDownList ID="ddlYYYYMM" CssClass="Label" Width="200px" runat="server" AppendDataBoundItems="true"
                        AutoPostBack="True" OnSelectedIndexChanged="ddlYYYYMM_SelectedIndexChanged">
                        <asp:ListItem Value="0" Text="---Select an option---"></asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
            <tr id="trBranch" runat="server" visible="false">
                <td class="Label">
                    Select Branch :
                </td>
                <td>
                    <asp:DropDownList ID="ddlBranch" CssClass="Label" Width="200px" runat="server" AppendDataBoundItems="true"
                        AutoPostBack="True" OnSelectedIndexChanged="ddlBranch_SelectedIndexChanged">
                        <asp:ListItem Value="0" Text="---Select an option---"></asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td class="Label">
                    Select Reference No :
                </td>
                <td>
                    <asp:DropDownList ID="ddlRefNo" CssClass="Label" Width="200px" runat="server" AppendDataBoundItems="true"
                        AutoPostBack="True">
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;
                </td>
                <td>
                    <asp:Button ID="btn_GetDetails" runat="server" UseSubmitBehavior="false" Text="Get Details" Width="100px"
                        OnClick="btn_GetDetails_Click" CssClass=" button orange" />
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    &nbsp;
                </td>
            </tr>
        </table>
        <ajax:TabContainer ID="TabContainer1" runat="server" Width="100%" 
            ActiveTabIndex="1">
            <ajax:TabPanel ID="TabPanel1" runat="server">
                <HeaderTemplate>
                    Contract Summary</HeaderTemplate>
                <ContentTemplate>
                    <div style="width: 100%; height: 400px; overflow: auto">
                        <asp:GridView ID="gvContractSummary" Font-Names="verdana" AutoGenerateColumns="False"
                            Width="100%" Font-Size="7pt" runat="server" BackColor="White" BorderColor="#CCCCCC"
                            BorderStyle="None" BorderWidth="1px" CellPadding="3">
                            <FooterStyle BackColor="White" ForeColor="#000066" />
                            <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#006699"></HeaderStyle>
                            <Columns>
                                <asp:TemplateField HeaderText="REFERENCE NO">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkRefNo" runat="server" OnClick="lnkContractNo_Click" Text='<%#Eval("F_REFERENCE_NO") %>'></asp:LinkButton></ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="YYYYMM">
                                    <ItemTemplate>
                                        <asp:Label ID="lblYYYYMM" runat="server" Text='<%#Eval("f_YYYYMM") %>'></asp:Label></ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="BRANCH">
                                    <ItemTemplate>
                                        <asp:Label ID="lblBranch" runat="server" Text='<%#Eval("BRANCH") %>'></asp:Label></ItemTemplate>
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="Total Cnt">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTotCount" runat="server" Text='<%#Eval("TotCnt") %>'></asp:Label></ItemTemplate>
                                    <ItemStyle Wrap="False" />
                                </asp:TemplateField>
                              <asp:TemplateField HeaderText="Processed Cnt">
                                    <ItemTemplate>
                                        <asp:Label ID="lblProcessCount" runat="server" Text='<%#Eval("ProcessCnt") %>'></asp:Label></ItemTemplate>
                                    <ItemStyle Wrap="False" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Reject Cnt">
                                    <ItemTemplate>
                                        <asp:Label ID="lblRejectCount" runat="server" Text='<%#Eval("RejectCnt") %>'></asp:Label></ItemTemplate>
                                    <ItemStyle Wrap="False" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Pending Cnt">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPendingCount" runat="server" Text='<%#Eval("PendingCnt") %>'></asp:Label></ItemTemplate>
                                    <ItemStyle Wrap="False" />
                                </asp:TemplateField>
                                  <asp:TemplateField HeaderText="NOTICE TYPE" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNoticeType" runat="server" Text='<%#Eval("f_NoticeType") %>'></asp:Label></ItemTemplate>
                                    <ItemStyle Wrap="False" />
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="Request Date">
                                    <ItemTemplate>
                                        <asp:Label ID="lblReqDate" runat="server" Text='<%#Eval("CreatedDate") %>'></asp:Label></ItemTemplate>
                                    <ItemStyle Wrap="False" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Request By">
                                    <ItemTemplate>
                                        <asp:Label ID="lblReqBy" runat="server" Text='<%#Eval("CreatedByUName") %>'></asp:Label></ItemTemplate>
                                    <ItemStyle Wrap="False" />
                                </asp:TemplateField>
                            </Columns>
                            <EmptyDataTemplate>
                                <div style="text-align: center; font-size: 14px; font-weight: bold; color: Red">
                                    No Data Found.</div>
                            </EmptyDataTemplate>
                            <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                            <RowStyle ForeColor="#000066" />
                            <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                            <SortedAscendingCellStyle BackColor="#F1F1F1" />
                            <SortedAscendingHeaderStyle BackColor="#007DBB" />
                            <SortedDescendingCellStyle BackColor="#CAC9C9" />
                            <SortedDescendingHeaderStyle BackColor="#00547E" />
                        </asp:GridView>
                    </div>
                </ContentTemplate>
            </ajax:TabPanel>
            <ajax:TabPanel ID="TabPanel2" runat="server">
                <HeaderTemplate>
                    Contract Details</HeaderTemplate>
                <ContentTemplate>
                    <table id="tblRefDtls" runat="server" visible="False" width="70%" style="font-weight: normal">
                     <tr runat="server">
                            <td colspan="2" runat="server">
                                &nbsp;
                            </td>
                        </tr>
                        <tr runat="server">
                            <td runat="server" >
                                Approval Type :
                            </td>
                            <td runat="server" >
                                <asp:DropDownList ID="ddlApprove" runat="server" Width="150px" AutoPostBack="True">
                                    <asp:ListItem Selected="True">Select</asp:ListItem>
                                    <asp:ListItem Value="A">Approve</asp:ListItem>
                                    <asp:ListItem Value="R">Reject</asp:ListItem>
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr runat="server">
                            <td colspan="2" runat="server">
                                &nbsp;
                            </td>
                        </tr>
                        <tr runat="server">
                            <td class="Label" runat="server">
                                Remark :
                            </td>
                            <td class="Label" runat="server">
                                <asp:TextBox ID="txtRemark" runat="server" Height="100px" TextMode="MultiLine" Width="350px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr runat="server">
                            <td colspan="2" runat="server">
                                &nbsp;
                            </td>
                        </tr>
                        <tr runat="server">
                            <td runat="server">
                                &nbsp;
                            </td>
                            <td runat="server">
                                <asp:Button ID="btnConfirm" runat="server" Text="Confirm" CssClass=" button orange" Width="80px"
                                    OnClientClick="return ConfirmationBox('Are you sure you want to Confirm Selected Contracts?');"
                                    OnClick="btnConfirm_Click"  />
                            </td>
                        </tr>
                        <tr runat="server">
                            <td colspan="2" runat="server">
                                &nbsp;
                            </td>
                        </tr>
                          <tr id="Tr1" runat="server">
                           
                            <td id="Td1" style="width: 250px" runat="server">
                                <asp:Label ID="_lblRefNo" runat="server" Text="Reference No"></asp:Label>
                                :&nbsp;
                                <asp:Label ID="lblRefNo" runat="server"></asp:Label>
                            </td>
                            <td id="Td2" runat="server">
                               &nbsp;&nbsp; <asp:Label ID="_lblReqBy" runat="server" Text="Requested By"></asp:Label>
                                :&nbsp;
                                <asp:Label ID="lblReqBy" runat="server"></asp:Label>
                            </td>
                           
                        </tr>
                    </table>
                   
                    <br />
                    <div style="width: 100%; height: 400px; overflow: auto">
                        <asp:GridView ID="gvContractDtl" Font-Names="verdana" AutoGenerateColumns="False"
                            Width="100%" Font-Size="7pt" runat="server" BackColor="White" BorderColor="#CCCCCC"
                            BorderStyle="None" BorderWidth="1px" CellPadding="3">
                            <FooterStyle BackColor="White" ForeColor="#000066" />
                            <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#006699"></HeaderStyle>
                            <Columns>
                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        <asp:CheckBox ID="chkHead" Text="ALL" runat="server" AutoPostBack="True" OnCheckedChanged="chkHead1_CheckedChanged" /></HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chk1" runat="server" /></ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Contract No">
                                    <ItemTemplate>
                                        <asp:Label ID="lblContractNo" runat="server" Text='<%#Eval("NEW_HPANO") %>'></asp:Label></ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Date">
                                    <ItemTemplate>
                                        <asp:Label ID="lblRegnCode" runat="server" Text='<%#Eval("hpa_date") %>'></asp:Label></ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Branch Name">
                                    <ItemTemplate>
                                        <asp:Label ID="lblBranchName" runat="server" Text='<%#Eval("brndes") %>'></asp:Label></ItemTemplate>
                                    <ItemStyle Wrap="False" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="State">
                                    <ItemTemplate>
                                        <asp:Label ID="lblRegionDesc" runat="server" Text='<%#Eval("state_des") %>'></asp:Label></ItemTemplate>
                                    <ItemStyle Wrap="False" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="AGE">
                                    <ItemTemplate>
                                        <asp:Label ID="lblStateDesc" runat="server" Text='<%#Eval("AGE") %>'></asp:Label></ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="PinCode">
                                    <ItemTemplate>
                                        <asp:Label ID="lblfolderName" runat="server" Text='<%#Eval("pin_code") %>'></asp:Label></ItemTemplate>
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="Gur Name">
                                    <ItemTemplate>
                                        <asp:Label ID="lblGu_Name" runat="server" Text='<%#Eval("gu_name") %>'></asp:Label></ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Gur PinCode">
                                    <ItemTemplate>
                                        <asp:Label ID="lblpath" runat="server" Text='<%#Eval("gu_Pincode") %>'></asp:Label></ItemTemplate>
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
                                <asp:TemplateField HeaderText="Refno" Visible="False">
                                    <ItemTemplate>
                                        <asp:Label ID="lblRefNo" runat="server" Text='<%#Eval("f_Reference_No") %>'></asp:Label></ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="CreatedDate" Visible="False">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCreatedDate" runat="server" Text='<%#Eval("CreatedDate") %>'></asp:Label></ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="CreatedBy" Visible="False">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCreatedBy" runat="server" Text='<%#Eval("CreatedBy") %>'></asp:Label></ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <EmptyDataTemplate>
                                <div style="text-align: center; font-size: 14px; font-weight: bold; color: Red">
                                    No Data Found.</div>
                            </EmptyDataTemplate>
                            <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                            <RowStyle ForeColor="#000066" />
                            <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                            <SortedAscendingCellStyle BackColor="#F1F1F1" />
                            <SortedAscendingHeaderStyle BackColor="#007DBB" />
                            <SortedDescendingCellStyle BackColor="#CAC9C9" />
                            <SortedDescendingHeaderStyle BackColor="#00547E" />
                        </asp:GridView>
                    </div>
                </ContentTemplate>
            </ajax:TabPanel>
        </ajax:TabContainer>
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
