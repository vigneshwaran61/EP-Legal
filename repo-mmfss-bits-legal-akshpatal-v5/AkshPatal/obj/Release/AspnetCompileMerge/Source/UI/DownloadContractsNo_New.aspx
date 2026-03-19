<%@ Page Title="" Language="C#"  MasterPageFile="~/MasterPage/AkshPatal.Master" AutoEventWireup="true" Inherits="UI_DownloadContractsNo_New" Codebehind="DownloadContractsNo_New.aspx.cs" %>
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
    <asp:UpdatePanel ID="upnlDownContract" runat="server">
<ContentTemplate>
    <br />
    <asp:Panel ID="pnlSearch" runat="server" GroupingText="Search Criteria" CssClass="Label"
        Font-Bold="true">
        <br />
        <table cellpadding="3" style="font-weight: normal" cellspacing="1" class="Text" width="90%">
            <tr>
                <td style="width: 15%;">
                    Select Type :
                </td>
                <td>
                    <asp:DropDownList ID="ddlType" runat="server" AutoPostBack="true" CssClass="Label"
                        Width="200px" OnSelectedIndexChanged="ddlType_SelectedIndexChanged">
                        <asp:ListItem Text="Select Type" Value="0"></asp:ListItem>
                        <asp:ListItem Text="ReferenceNo" Value="1"></asp:ListItem>
                        <asp:ListItem Text="LotNo" Value="2"></asp:ListItem>
                        <asp:ListItem Text="ContractNo" Value="3"></asp:ListItem>
                        <asp:ListItem Text="All Contract" Value="4"></asp:ListItem>
                     
                    </asp:DropDownList>
                </td>
            </tr>
            <tr runat="server" id="trRefno" visible="false">
                <td style="width: 22%;">
                    Select Reference No :
                </td>
                <td>
                    <asp:DropDownList ID="ddlRefNo" runat="server" AutoPostBack="true" CssClass="Label"
                        Width="200px" OnSelectedIndexChanged="ddlRefNo_SelectedIndexChanged1">
                    </asp:DropDownList>
                </td>
            </tr>
            <tr runat="server" id="trlotNo" visible="false">
                <td style="width: 15%;">
                    Select Lot No :
                </td>
                <td>
                    <asp:DropDownList ID="ddllotno" runat="server" AutoPostBack="true" CssClass="Label"
                        Width="200px" OnSelectedIndexChanged="ddllotno_SelectedIndexChanged">
                    </asp:DropDownList>
                </td>
            </tr>
            <tr runat="server" id="trContract" visible="false">
                <td style="width: 20%;">
                    Enter Contract No :
                </td>
                <td>
                    <asp:TextBox ID="txtContractNo" runat="server" OnTextChanged="txtContractNo_TextChanged"
                        AutoPostBack="True"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td colspan="2">
                  
                    <asp:HiddenField ID="hdnConfirm" runat="server" Value="0" />
                    <asp:HiddenField ID="hiddenField" runat="server" />
                </td>
            </tr>
        </table>
    </asp:Panel>
    <asp:Panel ID="pnldownloadContract" runat="server" GroupingText="Download" Visible="false"
        CssClass="Label" Font-Bold="true">
        <table width="80%" border="1px" style="border-color: #000000" cellspacing="0px" class="GridStyle">
            <tr>
                <td align="center" style="background-color: #787878;">
                    <asp:Label ID="Label1" runat="server" Text="Sr.No" CssClass="Label" Font-Bold="True"
                        Font-Names="Verdana" Font-Size="14px" BackColor="#787878" ForeColor="White"></asp:Label>
                </td>
                <td align="center" style="background-color: #787878;">
                    <asp:Label ID="Label2" runat="server" Text="Download Types" CssClass="Label" Font-Bold="True"
                        Font-Names="Verdana" Font-Size="14px" BackColor="#787878" ForeColor="White"></asp:Label>
                </td>
                <td align="center" style="background-color: #787878;">
                    <asp:Label ID="Label16" runat="server" Text="Count" CssClass="Label" Font-Bold="True"
                        Font-Names="Verdana" Font-Size="14px" BackColor="#787878" ForeColor="White"></asp:Label>
                </td>
                <td align="center" style="background-color: #787878;">
                    <asp:Label ID="Label3" runat="server" Text="Download" CssClass="Label" Font-Bold="True"
                        Font-Names="Verdana" Font-Size="14px" BackColor="#787878" ForeColor="White"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="center">
                    <asp:Label ID="Label4" runat="server" Text="1" CssClass="Label" Font-Names="Verdana"
                        Font-Size="12px"></asp:Label>
                </td>
                <td>
                    <asp:Label ID="Label5" runat="server" Text="Total Valid Contract" CssClass="Label"
                        Font-Names="Verdana" Font-Size="12px"></asp:Label>
                </td>
                <td align="right">
                    <asp:Label ID="lblValidCount" runat="server" CssClass="Label" Font-Names="Verdana"
                        Font-Size="12px"></asp:Label>
                </td>
                <td align="center">
                    <asp:ImageButton ID="imgdownload" runat="server" Width="110px" Height="20px" ImageUrl="~/Images/download (1).jpg"
                        ToolTip="Download" OnClick="imgdownload_Click" />
                </td>
            </tr>
            <tr>
                <td align="center">
                    <asp:Label ID="Label6" runat="server" Text="2" CssClass="Label" Font-Names="Verdana"
                        Font-Size="12px"></asp:Label>
                </td>
                <td>
                    <asp:Label ID="Label7" runat="server" Text="Total InValid Contract" CssClass="Label"
                        Font-Names="Verdana" Font-Size="12px"></asp:Label>
                </td>
                <td align="right">
                    <asp:Label ID="lblInvalidCount" runat="server" CssClass="Label" Font-Names="Verdana"
                        Font-Size="12px"></asp:Label>
                </td>
                <td align="center">
                    <asp:ImageButton ID="imgbtnInvalid" runat="server" Width="110px" Height="20px" ImageUrl="~/Images/download (1).jpg"
                        ToolTip="Download" OnClick="imgbtnInvalid_Click" />
                </td>
            </tr>
            <tr>
                <td align="center">
                    <asp:Label ID="Label8" runat="server" Text="3" CssClass="Label" Font-Names="Verdana"
                        Font-Size="12px"></asp:Label>
                </td>
                <td>
                    <asp:Label ID="Label9" runat="server" Text="Total Duplicate Contract" CssClass="Label"
                        Font-Names="Verdana" Font-Size="12px"></asp:Label>
                </td>
                <td align="right">
                    <asp:Label ID="lblDuplicateCount" runat="server" CssClass="Label" Font-Names="Verdana"
                        Font-Size="12px"></asp:Label>
                </td>
                <td align="center">
                    <asp:ImageButton ID="imgbtnDup" runat="server" Width="110px" Height="20px" ImageUrl="~/Images/download (1).jpg"
                        ToolTip="Download" OnClick="imgbtnDup_Click" />
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    &nbsp;
                </td>
            </tr>
        </table>
    </asp:Panel>
    <asp:Panel ID="pnlAllDownload" runat="server" GroupingText="Download" Visible="false"
        CssClass="Label" Font-Bold="true">
        <table width="80%" border="1px" style="border-color: #000000" cellspacing="0px" class="GridStyle">
            <tr>
                <td align="center" style="background-color: #787878;">
                    <asp:Label ID="Label14" runat="server" Text="Sr.No" CssClass="Label" Font-Bold="True"
                        Font-Names="Verdana" Font-Size="14px" BackColor="#787878" ForeColor="White"></asp:Label>
                </td>
                <td align="center" style="background-color: #787878;">
                    <asp:Label ID="Label15" runat="server" Text="Download Types" CssClass="Label" Font-Bold="True"
                        Font-Names="Verdana" Font-Size="14px" BackColor="#787878" ForeColor="White"></asp:Label>
                </td>
                <td align="center" style="background-color: #787878;">
                    <asp:Label ID="Label17" runat="server" Text="Count" CssClass="Label" Font-Bold="True"
                        Font-Names="Verdana" Font-Size="14px" BackColor="#787878" ForeColor="White"></asp:Label>
                </td>
                  <td align="center" style="background-color: #787878;">
                    <asp:Label ID="Label20" runat="server" Text="Export Type" CssClass="Label" Font-Bold="True"
                        Font-Names="Verdana" Font-Size="14px" BackColor="#787878" ForeColor="White"></asp:Label>
                </td>
                <td align="center" style="background-color: #787878;">
                    <asp:Label ID="Label18" runat="server" Text="Download" CssClass="Label" Font-Bold="True"
                        Font-Names="Verdana" Font-Size="14px" BackColor="#787878" ForeColor="White"></asp:Label>
                </td>
            </tr>
         
            <tr>
                <td align="center">
                    <asp:Label ID="Label31" runat="server" Text="2" CssClass="Label" Font-Names="Verdana"
                        Font-Size="12px"></asp:Label>
                </td>
                <td align="center">
                    <asp:Label ID="Label32" runat="server" Text=" All Letigated Contract" CssClass="Label"
                        Font-Names="Verdana" Font-Size="12px"></asp:Label>
                </td>
                <td align="center">
                    <asp:Label ID="lblLetigatedCount" runat="server" CssClass="Label" Font-Names="Verdana"
                        Font-Size="12px"></asp:Label>
                </td>
                 <td align="center">
                    <asp:DropDownList ID="ddl_ExportType_Litigated" CssClass="DropWondStyle" runat="server">
                                        <asp:ListItem  Value="xlsx" Text="xlsx"></asp:ListItem>
                                        <asp:ListItem Value="xls" Text="xls"></asp:ListItem>
                                        <asp:ListItem Value="txt" Selected="True" Text="Text"></asp:ListItem>
                                        <asp:ListItem Value="TSV" Text="TSV"></asp:ListItem>
                                        <asp:ListItem Value="CSV" Text="CSV"></asp:ListItem>
                                    </asp:DropDownList>

                    </td>
                <td align="center">
                    <asp:ImageButton ID="ImgBtn_Down_Litigated" runat="server" Width="110px" 
                        Height="20px" ImageUrl="~/Images/download (1).jpg"
                        ToolTip="Download" onclick="ImgBtn_Down_Litigated_Click"  />
                </td>
            </tr>
            <tr>
                    <td align="center">
                        <asp:Label ID="Label30" runat="server" CssClass="Label" Font-Names="Verdana" 
                            Font-Size="12px" Text="1"></asp:Label>
                    </td>
                    <td  align="center">
                        <asp:Label ID="Label41" runat="server" CssClass="Label" Font-Names="Verdana" 
                            Font-Size="12px" Text="Total Valid Contract"></asp:Label>
                    </td>
                    <td align="center">
                        <asp:Label ID="lblvalidCnt" runat="server" CssClass="Label" 
                            Font-Names="Verdana" Font-Size="12px"></asp:Label>
                    </td>
                     <td align="center">
                    <asp:DropDownList ID="ddl_ExportType_valid" CssClass="DropWondStyle" runat="server">
                                        <asp:ListItem  Value="xlsx" Text="xlsx"></asp:ListItem>
                                        <asp:ListItem Value="xls" Text="xls"></asp:ListItem>
                                        <asp:ListItem Value="txt" Selected="True" Text="Text"></asp:ListItem>
                                        <asp:ListItem Value="TSV" Text="TSV"></asp:ListItem>
                                        <asp:ListItem Value="CSV" Text="CSV"></asp:ListItem>
                                    </asp:DropDownList>

                    </td>
                    <td align="center">
                        <asp:ImageButton ID="ImgBtn_Down_Valid" runat="server" Height="20px" 
                            ImageUrl="~/Images/download (1).jpg" 
                            ToolTip="Download" Width="110px" onclick="ImgBtn_Down_Valid_Click" />
                    </td>
                </tr>
                <tr>
                    <td align="center">
                        <asp:Label ID="Label43" runat="server" CssClass="Label" Font-Names="Verdana" 
                            Font-Size="12px" Text="2"></asp:Label>
                    </td>
                    <td  align="center">
                        <asp:Label ID="Label44" runat="server" CssClass="Label" Font-Names="Verdana" 
                            Font-Size="12px" Text="Total InValid Contract"></asp:Label>
                    </td>
                    <td align="center">
                        <asp:Label ID="lblInvalidCnt" runat="server" CssClass="Label" 
                            Font-Names="Verdana" Font-Size="12px"></asp:Label>
                    </td>
                    <td align="center">
                    <asp:DropDownList ID="ddl_ExportType_Invalid" CssClass="DropWondStyle" runat="server">
                                        <asp:ListItem  Value="xlsx" Text="xlsx"></asp:ListItem>
                                        <asp:ListItem Value="xls" Text="xls"></asp:ListItem>
                                         <asp:ListItem Value="txt" Selected="True" Text="Text"></asp:ListItem>
                                        <asp:ListItem Value="TSV" Text="TSV"></asp:ListItem>
                                        <asp:ListItem Value="CSV" Text="CSV"></asp:ListItem>
                                    </asp:DropDownList>

                    </td>
                    <td align="center">
                        <asp:ImageButton ID="ImgBtn_Down_InValid" runat="server" Height="20px" 
                            ImageUrl="~/Images/download (1).jpg" 
                            ToolTip="Download" Width="110px" onclick="ImgBtn_Down_InValid_Click"  />
                    </td>
                </tr>
            <tr>
                <td colspan="4">
                    &nbsp;
                </td>
            </tr>
        </table>
    </asp:Panel>
    <asp:Panel ID="pnlLot" runat="server" GroupingText="Download LotWise" Visible="false"
        CssClass="Label" Font-Bold="true">
        <table width="80%" border="1px" style="border-color: #000000" cellspacing="0px" class="GridStyle">
            <tr>
                <td align="center" style="background-color: #787878;">
                    <asp:Label ID="Label10" runat="server" Text="Sr.No" CssClass="Label" Font-Bold="True"
                        Font-Names="Verdana" Font-Size="14px" BackColor="#787878" ForeColor="White"></asp:Label>
                </td>
                <td align="center" style="background-color: #787878;">
                    <asp:Label ID="Label11" runat="server" Text="Download Types" CssClass="Label" Font-Bold="True"
                        Font-Names="Verdana" Font-Size="14px" BackColor="#787878" ForeColor="White"></asp:Label>
                </td>
                <td align="center" style="background-color: #787878;">
                    <asp:Label ID="Label12" runat="server" Text="Count" CssClass="Label" Font-Bold="True"
                        Font-Names="Verdana" Font-Size="14px" BackColor="#787878" ForeColor="White"></asp:Label>
                </td>
                <td align="center" style="background-color: #787878;">
                    <asp:Label ID="Label13" runat="server" Text="Download" CssClass="Label" Font-Bold="True"
                        Font-Names="Verdana" Font-Size="14px" BackColor="#787878" ForeColor="White"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="center">
                    <asp:Label ID="Label19" runat="server" Text="1" CssClass="Label" Font-Names="Verdana"
                        Font-Size="12px"></asp:Label>
                </td>
                <td>
                    <asp:Label ID="lbllotNo" runat="server" CssClass="Label" Font-Names="Verdana" Font-Size="12px"></asp:Label>
                </td>
                <td align="right">
                    <asp:Label ID="lbllotcount" runat="server" CssClass="Label" Font-Names="Verdana"
                        Font-Size="12px"></asp:Label>
                </td>
                <td align="center">
                    <asp:ImageButton ID="imgbtnLot" runat="server" Width="110px" Height="20px" ImageUrl="~/Images/download (1).jpg"
                        ToolTip="Download" OnClick="imgbtnLot_Click" />
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    &nbsp;
                </td>
            </tr>
        </table>
    </asp:Panel>
    <asp:Panel ID="pnlContract" runat="server" GroupingText="Download LotWise" Visible="false"
        CssClass="Label" Font-Bold="true">
        <table width="80%" border="1px" style="border-color: #000000" cellspacing="0px" class="GridStyle">
            <tr>
                <td colspan="4">
                    <asp:GridView ID="grvContract" runat="server" AutoGenerateColumns="false" Font-Names="verdana"
                        Font-Size="7pt" Width="100%">
                        <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878 "></HeaderStyle>
                        <Columns>
                            <asp:TemplateField HeaderText="Contract No">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkcontract" OnClick="lnkcontract_Click" runat="server" Text='<%#Eval("CONTRACTNO") %>'></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="REASON">
                                <ItemTemplate>
                                    <asp:Label ID="lblRegnCode" runat="server" Text='<%#Eval("REASON") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Status">
                                <ItemTemplate>
                                    <asp:Label ID="lblBranch" runat="server" Text='<%#Eval("Flag") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    &nbsp;
                </td>
            </tr>
        </table>
    </asp:Panel>
    <asp:Panel ID="pnlValidInvalid" runat="server" GroupingText="Download" Visible="false"
        CssClass="Label" Font-Bold="true"><br />
        <table width="80%" cellspacing="0px" class="">
            <tr>
                <td>
                    <asp:CheckBox ID="chkAge" Text="Age" runat="server" Checked="True" 
                        Enabled="False" />
                    &nbsp;&nbsp;<asp:DropDownList ID="ddlAgeCondition" runat="server" OnSelectedIndexChanged="ddlAgeCondition_SelectedIndexChanged">
                        <asp:ListItem>--Select Condition--</asp:ListItem>
                        <asp:ListItem>&gt;</asp:ListItem>
                        <asp:ListItem>&lt;</asp:ListItem>
                        <asp:ListItem>=</asp:ListItem>
                        <asp:ListItem Selected="True">&gt;=</asp:ListItem>
                        <asp:ListItem>&lt;=</asp:ListItem>
                    </asp:DropDownList>
                    &nbsp;
                    <asp:DropDownList ID="ddlAge" runat="server">
                        <asp:ListItem>--Select Age--</asp:ListItem>
                    </asp:DropDownList>
                </td>
                <td>
                    <asp:CheckBox ID="chkPIN" runat="server" Checked="True" Text="PIN Code" Enabled="False" />
                </td>
            </tr>
            <tr>
                <td>
                    <asp:CheckBox ID="chkEngNo" runat="server" Checked="True" 
                        Text="EngNo/ChsNo/RegNo" />
                </td>
                <td>
                    <asp:CheckBox ID="chkgu_Pincode" runat="server" Checked="True" Enabled="False" Text="Guarantor PIN Code &amp; Guarantor Name" />
                </td>
            </tr>
            <tr>
                <td>
                    <asp:CheckBox ID="chkStatus" runat="server" Checked="True" Text="Status" />
                    &nbsp;
                    <asp:DropDownList ID="ddlStatus" runat="server">
                        <asp:ListItem>--Select--</asp:ListItem>
                        <asp:ListItem Value="'L'">L</asp:ListItem>
                        <asp:ListItem Value="'R'">R</asp:ListItem>
                        <asp:ListItem Value="'U'">U</asp:ListItem>
                        <asp:ListItem Value="'L','U'">L &amp; U</asp:ListItem>
                        <asp:ListItem Value="'L','R','U'">All</asp:ListItem>
                    </asp:DropDownList>
                </td>
                <td>
                    <asp:CheckBox ID="chkRecallContract" runat="server" Checked="True" Enabled="False"
                        Text="Recall Contract" />
                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td>
                    <asp:CheckBox ID="chkGoldLoan" runat="server" Checked="True" Enabled="False" Text="Gold Loan" />
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;</td>
                <td>
                    <asp:CheckBox ID="chkPersonalLoan" runat="server" Checked="True" Enabled="False"
                        Text="Personal Loan" />
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Button ID="btn_Submit" runat="server" OnClick="btn_Submit_Click" Text="Generate" />
                    &nbsp;
                    <asp:Label ID="lbl_status" runat="server" Text=""></asp:Label>
                </td>
                <td>
                    &nbsp;
                </td>
            </tr>
        </table><br />
          <asp:Panel ID="pnlValidInvalidContract" runat="server" CssClass="Label" 
            Font-Bold="true" Visible="false">
            <table border="1px" cellspacing="0px" class="GridStyle" 
                style="border-color: #000000" width="80%">
                <tr>
                    <td align="center" style="background-color: #787878;">
                        <asp:Label ID="Label33" runat="server" BackColor="#787878" CssClass="Label" 
                            Font-Bold="True" Font-Names="Verdana" Font-Size="14px" ForeColor="White" 
                            Text="Sr.No"></asp:Label>
                    </td>
                    <td align="center" style="background-color: #787878;">
                        <asp:Label ID="Label34" runat="server" BackColor="#787878" CssClass="Label" 
                            Font-Bold="True" Font-Names="Verdana" Font-Size="14px" ForeColor="White" 
                            Text="Download Types"></asp:Label>
                    </td>
                    <td align="center" style="background-color: #787878;">
                        <asp:Label ID="Label35" runat="server" BackColor="#787878" CssClass="Label" 
                            Font-Bold="True" Font-Names="Verdana" Font-Size="14px" ForeColor="White" 
                            Text="Count"></asp:Label>
                    </td>
                     <td align="center" style="background-color: #787878;">
                    <asp:Label ID="Label22" runat="server" BackColor="#787878" CssClass="Label" 
                            Font-Bold="True" Font-Names="Verdana" Font-Size="14px" ForeColor="White" 
                            Text="Format"></asp:Label>
                    </td>
                    <td align="center" style="background-color: #787878;">
                        <asp:Label ID="Label36" runat="server" BackColor="#787878" CssClass="Label" 
                            Font-Bold="True" Font-Names="Verdana" Font-Size="14px" ForeColor="White" 
                            Text="Download"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="center">
                        <asp:Label ID="Label37" runat="server" CssClass="Label" Font-Names="Verdana" 
                            Font-Size="12px" Text="1"></asp:Label>
                    </td>
                    <td  align="center">
                        <asp:Label ID="Label38" runat="server" CssClass="Label" Font-Names="Verdana" 
                            Font-Size="12px" Text="Total Valid Contract"></asp:Label>
                    </td>
                    <td align="center">
                        <asp:Label ID="lblValidCount0" runat="server" CssClass="Label" 
                            Font-Names="Verdana" Font-Size="12px"></asp:Label>
                    </td>
                     <td align="center">
                    <asp:DropDownList ID="ddlExportTypeValid" CssClass="DropWondStyle" runat="server">
                                        <asp:ListItem  Value="xlsx" Text="xlsx"></asp:ListItem>
                                        <asp:ListItem Value="xls" Text="xls"></asp:ListItem>
                                        <asp:ListItem Value="txt" Selected="True" Text="Text"></asp:ListItem>
                                        <asp:ListItem Value="TSV" Text="TSV"></asp:ListItem>
                                        <asp:ListItem Value="CSV" Text="CSV"></asp:ListItem>
                                    </asp:DropDownList>

                    </td>
                    <td align="center">
                        <asp:ImageButton ID="imgdownloadValid" runat="server" Height="20px" 
                            ImageUrl="~/Images/download (1).jpg" 
                            ToolTip="Download" Width="110px" onclick="imgdownloadValid_Click" />
                    </td>
                </tr>
                <tr>
                    <td align="center">
                        <asp:Label ID="Label39" runat="server" CssClass="Label" Font-Names="Verdana" 
                            Font-Size="12px" Text="2"></asp:Label>
                    </td>
                    <td  align="center">
                        <asp:Label ID="Label40" runat="server" CssClass="Label" Font-Names="Verdana" 
                            Font-Size="12px" Text="Total InValid Contract"></asp:Label>
                    </td>
                    <td align="center">
                        <asp:Label ID="lblInvalidCount0" runat="server" CssClass="Label" 
                            Font-Names="Verdana" Font-Size="12px"></asp:Label>
                    </td>
                    <td align="center">
                    <asp:DropDownList ID="ddlExportTypeInvalid" CssClass="DropWondStyle" runat="server">
                                        <asp:ListItem  Value="xlsx" Text="xlsx"></asp:ListItem>
                                        <asp:ListItem Value="xls" Text="xls"></asp:ListItem>
                                         <asp:ListItem Value="txt" Selected="True" Text="Text"></asp:ListItem>
                                        <asp:ListItem Value="TSV" Text="TSV"></asp:ListItem>
                                        <asp:ListItem Value="CSV" Text="CSV"></asp:ListItem>
                                    </asp:DropDownList>

                    </td>
                    <td align="center">
                        <asp:ImageButton ID="imgdownloadInvalid" runat="server" Height="20px" 
                            ImageUrl="~/Images/download (1).jpg" 
                            ToolTip="Download" Width="110px" onclick="imgdownloadInvalid_Click" />
                    </td>
                </tr>
           
            </table>
        </asp:Panel>
        <asp:ListBox ID="ListBox1" runat="server" Width="80%" Height="150px" Visible="false">
        </asp:ListBox>
        <br />
      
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

