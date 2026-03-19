<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/LegalEmpolyee.Master"
    AutoEventWireup="true" CodeBehind="StateAllocationAuth2.aspx.cs" Inherits="AkshPatal.UI.StateAllocationAuth2" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1"%>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="../CSS/StyleSheet.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript">
        function ClientItemSelected(sender, e) {

            $get("<%=hfCustomerId.ClientID %>").value = e.get_value();
        }
        function ClientItemSelected1(sender, e) {

            $get("<%=hfCustomerId.ClientID %>").value = e.get_value();
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <table width="100%" class="Text">
        <tr valign="top">
            <td>
                Month
            </td>
            <td>
                :
            </td>
            <td>
                <asp:DropDownList ID="ddlMonth" CssClass="DropWondStyle" Enabled="false" runat="server"
                    AppendDataBoundItems="true">
                    <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                </asp:DropDownList>
            </td>
            <td>
                Year
            </td>
            <td>
                :
            </td>
            <td>
                <asp:DropDownList ID="ddlYear" CssClass="DropWondStyle" Enabled="false" runat="server"
                    AppendDataBoundItems="true">
                    <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td>
                State
            </td>
            <td>
                :
            </td>
            <td>
                <%--           <asp:DropDownList ID="ddlState" CssClass="DropWondStyle" runat="server" AppendDataBoundItems="true">
                    <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                </asp:DropDownList>--%>
                <asp:TextBox ID="txtState" CssClass="DropWondStyle" TabIndex="2" runat="server"></asp:TextBox>
                <asp:HiddenField ID="hfCustomerId" runat="server" />
                <div id="divwidth">
                </div>
                <cc1:autocompleteextender id="aceState" runat="server" targetcontrolid="txtState"
                    minimumprefixlength="1" servicemethod="SearchState" servicepath="~/WebService.asmx"
                    onclientitemselected="ClientItemSelected" completionlistelementid="divwidth"
                    completionlistcssclass="CompletionList" completionlistitemcssclass="CompletionListItem"
                    completionlisthighlighteditemcssclass="CompletionListHighlightedItem">
        </cc1:autocompleteextender>
            </td>
            <td>
                <asp:Button ID="btnProcess" runat="server" Text="Go" OnClick="btnProcess_Click" />
            </td>
        </tr>
        <tr>
            <td>
                <asp:Button ID="btnSave" runat="server" Text="Save" Visible="false" OnClick="btnSave_Click" />
            </td>
        </tr>
        <tr>
            <td colspan="6">
                <asp:GridView ID="gvEmployeeList" runat="server" OnRowDataBound="gvEmployeeList_RowDataBound"
                    EmptyDataText="No Data Found" Width="100%" AutoGenerateColumns="false" Font-Names="verdana"
                    Font-Size="7pt">
                    <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878 "></HeaderStyle>
                    <Columns>
                        <asp:TemplateField>
                            <HeaderTemplate>
                                <asp:LinkButton runat="Server" ForeColor="White" Font-Bold="True" BackColor="#787878"
                                    Text="Select All" OnClick="btnALL_Click" AutoPostBack="true" ID="lnkAll"></asp:LinkButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="cb" runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="EMP Code">
                            <ItemTemplate>
                                <asp:Label ID="lblEMPCode" runat="server" Text='<%# Bind("EMPCODE") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="EMP Name">
                            <ItemTemplate>
                                <asp:Label ID="lblEMPName" runat="server" Text='<%# Bind("EMPName") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="BranchName" HeaderText="Branch Name" />
                        <asp:TemplateField HeaderText="AgeGreatedThen12">
                            <ItemTemplate>
                                <asp:Label ID="lblAge" runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="BD">
                            <ItemTemplate>
                                <asp:Label ID="lblBD" runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="DL">
                            <ItemTemplate>
                                <asp:Label ID="lblDL" runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField Visible="false">
                            <ItemTemplate>
                                <asp:Label ID="lblStateID" runat="server" Text='<%# Bind("StateID") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField Visible="false">
                            <ItemTemplate>
                                <asp:Label ID="lblEMPID" runat="server" Text='<%# Bind("EMPID") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField Visible="false">
                            <ItemTemplate>
                                <asp:Label ID="lblBranchCode" runat="server" Text='<%# Bind("BranchCode") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </td>
        </tr>
    </table>
</asp:Content>
