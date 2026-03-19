<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/AkshPatal.Master" AutoEventWireup="true"
    CodeBehind="Search_LA.aspx.cs" Inherits="AkshPatal.Transaction.CaseTracking.Search_LA" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table width="100%">
                <tr>
                    <td align="left" valign="top">
                        <fieldset class="Pannel" style="width: 550px">
                            <legend>Serach Criteria</legend>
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
                                    <td valign="top" width="35%">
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
                                        <asp:CheckBox ID="chkSearch" runat="server" AutoPostBack="true" OnCheckedChanged="chkSearch_CheckedChanged" />
                                    </td>
                                    <td valign="top" align="left" class="td_Subtitle" width="20%">
                                        Search By
                                    </td>
                                    <td valign="top" align="left" width="5px">
                                        :
                                    </td>
                                    <td valign="top" width="35%">
                                        <asp:DropDownList ID="ddlSearchBY" TabIndex="1" Enabled="false" runat="server" Width="130px"
                                            AutoPostBack="true" AppendDataBoundItems="true" CssClass="DropWondStyle" OnSelectedIndexChanged="ddlSearchBY_SelectedIndexChanged">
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
                                        <asp:CheckBox ID="chkDate" runat="server" AutoPostBack="true" OnCheckedChanged="chkDate_CheckedChanged" />
                                    </td>
                                    <td valign="top" align="left" class="td_Subtitle">
                                        From Date
                                    </td>
                                    <td valign="top" align="left">
                                        :
                                    </td>
                                    <td valign="top" class="td_Subtitle">
                                        <asp:TextBox ID="txtfrom" runat="server" onKeyDown="preventBackspace();" Text="DD/MM/YYYY"
                                            CssClass="Cal_Text"></asp:TextBox>
                                        <asp:Image Enabled="false" ID="Image3" Width="15px" ImageAlign="AbsMiddle" runat="server"
                                            ImageUrl="~/Images/cal.gif" />
                                        <ACKT:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtfrom"
                                            PopupButtonID="Image3" Format="dd/MM/yyyy">
                                        </ACKT:CalendarExtender>
                                    </td>
                                    <td valign="top" align="left" class="td_Subtitle">
                                        To Date
                                    </td>
                                    <td valign="top" align="left">
                                        :
                                    </td>
                                    <td valign="top" class="td_Subtitle">
                                        <asp:TextBox ID="txtto" runat="server" onKeyDown="preventBackspace();" Text="DD/MM/YYYY"
                                            CssClass="Cal_Text"></asp:TextBox>
                                        <asp:Image ID="Image1" Width="15px" Enabled="false" ImageAlign="AbsMiddle" runat="server"
                                            ImageUrl="~/Images/cal.gif" />
                                        <ACKT:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txtto"
                                            PopupButtonID="Image1" Format="dd/MM/yyyy">
                                        </ACKT:CalendarExtender>
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                    </td>
                </tr>
                <tr>
                    <td colspan="6" style="color: red; font-size: 9pt">
                        <asp:Label ID="lblRecordmsg" ForeColor="Gray" runat="server">.</asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:GridView runat="server" Width="100%" ID="gvData" AutoGenerateColumns="False"
                            CssClass="GridStyle" OnRowCommand="gvData_RowCommand">
                            <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878 "></HeaderStyle>
                            <Columns>
                                <asp:TemplateField AccessibleHeaderText="Edit">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkBtn" runat="server" CommandArgument='<%# Eval("SysCaseNo") %>'
                                            Text="Edit">                                        
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                        <asp:HiddenField ID="hdurl" runat="server" />
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
    <script type="text/javascript">
        function preventBackspace(e) {
            var evt = e || window.event;
            if (evt) {
                var keyCode = evt.charCode || evt.keyCode;
                if (keyCode === 8) {
                    if (evt.preventDefault) {
                        evt.preventDefault();
                    } else {
                        evt.returnValue = false;
                    }
                }
            }
        }
    </script>
</asp:Content>
