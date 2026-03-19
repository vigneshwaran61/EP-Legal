<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/LegalEmpolyee.Master"
    AutoEventWireup="true" CodeBehind="BranchAllocationAuth1.aspx.cs" Inherits="AkshPatal.UI.BranchAllocationAuth1" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="../CSS/StyleSheet.css" rel="stylesheet" type="text/css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        function ClientItemSelected(sender, e) {
            $get("<%=hfStateId.ClientID %>").value = e.get_value();
        }
        function ClientItemSelected1(sender, e) {
            $get("<%=hdBranch.ClientID %>").value = e.get_value();
        }
    </script>
    <table width="100%" class="Text">
        <tr valign="top">
            <td style="width: 10%;">
                Month
            </td>
            <td style="width: 20%;">
                <asp:DropDownList CssClass="DropWondStyle" Enabled="false" DataTextField="f_Month"
                    DataValueField="f_Month_No" AppendDataBoundItems="true" runat="server" ID="ddlMonth"
                    TabIndex="0">
                    <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                </asp:DropDownList>
            </td>
            <td style="width: 10%;">
                Year
            </td>
            <td style="width: 60%;" colspan="2">
                <asp:DropDownList CssClass="DropWondStyle" Enabled="false" TabIndex="1" AppendDataBoundItems="true"
                    AutoPostBack="true" DataTextField="f_Year" DataValueField="f_Year_No" runat="server"
                    ID="ddlYear">
                    <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td>
                State
            </td>
            <td>
                <asp:TextBox ID="txtState" Font-Size="Small" TabIndex="1" runat="server" AutoPostBack="true"
                    OnTextChanged="txtState_TextChanged"></asp:TextBox>
                <asp:HiddenField ID="hfStateId" runat="server" />
                <div id="divwidth">
                </div>
                <cc1:autocompleteextender id="aceState" runat="server" targetcontrolid="txtState"
                    minimumprefixlength="1" servicemethod="SearchState" servicepath="~/WebService.asmx"
                    completionlistelementid="divwidth" completionlistcssclass="CompletionList" completionlistitemcssclass="CompletionListItem"
                    completionlisthighlighteditemcssclass="CompletionListHighlightedItem" onclientitemselected="ClientItemSelected">
        </cc1:autocompleteextender>
            </td>
            <td width="10%">
                <asp:Label ID="lblBranchName" Text="Branch" runat="server"></asp:Label>
            </td>
            <td width="20%">
                <asp:TextBox ID="txtSearchBranch" AutoPostBack="false" TabIndex="2" runat="server"></asp:TextBox>
                <asp:HiddenField ID="hdBranch" runat="server" />
                <div id="div1">
                </div>
                <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods="true"></asp:ScriptManager>

                <cc1:autocompleteextender id="AutoCompleteExtender2" runat="server" targetcontrolid="txtSearchBranch"
                    minimumprefixlength="1" servicemethod="SearchBranch" servicepath="~/WebService.asmx"
                    completionlistelementid="div1" completionlistcssclass="CompletionList" completionlistitemcssclass="CompletionListItem"
                    completionlisthighlighteditemcssclass="CompletionListHighlightedItem" onclientitemselected="ClientItemSelected1">
        </cc1:autocompleteextender>
            </td>
            <td align="left">
                <asp:Button runat="server" TabIndex="3" ID="btnProcess" Text="GO" OnClick="btnProcess_Click"
                    Style="height: 26px" />
            </td>
        </tr>
        <tr>
            <td>
                <asp:Button runat="server" TabIndex="4" ID="btnSave" Text="Save" Visible="false"
                    Style="height: 26px" OnClick="btnSave_Click" />
            </td>
        </tr>
        <tr>
            <td colspan="4">
                <fieldset id="fEmpBranch" runat="server" visible="false">
                    <legend>Branch Employee Mapping List</legend>
                    <asp:GridView Width="100%" PageSize="10" AllowPaging="false" EmptyDataText="No Data Found"
                        DataKeyNames="ID" PagerStyle-VerticalAlign="Middle" runat="server" AutoGenerateColumns="False"
                        ID="gvLnkEmp" Font-Names="verdana" Font-Size="7pt">
                        <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878 "></HeaderStyle>
                        <Columns>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    <asp:LinkButton runat="Server" ForeColor="White" Font-Bold="True" BackColor="#787878"
                                        Text="Select" OnClick="btnALL_Click" AutoPostBack="true" ID="lnkAll"></asp:LinkButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkSelect" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="EMPCODE" HeaderText="Emp Code" SortExpression="EMPCODE" />
                            <asp:BoundField DataField="EMPNAME" HeaderText="Employee Name" SortExpression="EMPNAME" />
                            <asp:BoundField DataField="State" HeaderText="State" SortExpression="State" />
                            <asp:BoundField DataField="BRANCH_NAME" HeaderText="Branch" SortExpression="BRANCH_NAME" />
                        </Columns>
                    </asp:GridView>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>
