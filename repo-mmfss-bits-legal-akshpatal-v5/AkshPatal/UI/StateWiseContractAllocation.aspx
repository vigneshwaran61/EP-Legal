<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/LegalEmpolyee.Master"
    AutoEventWireup="true" CodeBehind="StateWiseContractAllocation.aspx.cs" Inherits="AkshPatal.UI.StateWiseContractAllocation" %>

    <%@ Register TagPrefix="cc1" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="../CSS/StyleSheet.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        .modalBackground
        {
            background-color: Gray;
            filter: alpha(opacity=80);
            opacity: 0.8;
            z-index: 10000;
        }
        .POPopup
        {
            min-width: 760px;
            min-height: 450px;
            background: white;
        }
    </style>
    <script type="text/javascript">
        function StatePopup() {
            var vendor = document.getElementById('ccState_txtState').value;
            var myArgs = new Array(vendor);
            var winSettings = "center:yes;resizable:no;dialogHeight:450px;dialogWidth:725px;";
            var myArgs = window.showModalDialog("Lkp_State.aspx", myArgs, winSettings);
            if (myArgs == null) {
            }
            else {

                document.getElementById('ccState_txtState').value = myArgs[2];
                document.getElementById('ccState_lblCode').value = myArgs[1];
                // document.getElementById('ccState_').value = myArgs[0];
            }
        }
        function ClientItemSelected(sender, e) {

            $get("<%=hfCustomerId.ClientID %>").value = e.get_value();
        }
        function ClientItemSelected1(sender, e) {

            $get("<%=hfCustomerId.ClientID %>").value = e.get_value();
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <div>
        <table>
            <tr valign="top">
                <td colspan="7" align="center">
                    <asp:Label ID="lblmsg" ForeColor="Blue" runat="server"></asp:Label>
                </td>
            </tr>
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
                        <asp:ListItem Value="0" Text="Please Select">
                        </asp:ListItem>
                    </asp:DropDownList>
                </td>
                <td>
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
                        <asp:ListItem Value="0" Text="Please Select">
                        </asp:ListItem>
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
                    <%--                    <asp:DropDownList ID="ddlState" runat="server" CssClass="DropWondStyle" AppendDataBoundItems="true"
                        AutoPostBack="True" OnSelectedIndexChanged="ddlState_SelectedIndexChanged">
                        <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                    </asp:DropDownList>--%>
                    <asp:TextBox ID="txtState" CssClass="DropWondStyle" TabIndex="2" runat="server">
                    </asp:TextBox>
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
                    <asp:Button runat="server" TabIndex="4" ID="btn_go" Text="GO" OnClick="btn_go_Click" />
                </td>
            </tr>
        </table>
    </div>
    <div>
        <table>
            <tr>
                <td>
                    <asp:GridView ID="gvEmployeeList" runat="server" AutoGenerateColumns="false" OnRowDataBound="gvEmployeeList_RowDataBound"
                        Font-Names="verdana" Font-Size="10pt">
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
                            <asp:TemplateField HeaderText="AgeGreatedThan11">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lblAge" runat="server" OnClick="imgbtnAge_Click"></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="BD">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lblBD" runat="server" OnClick="imgbtnBD_Click"></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="DL">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lblDL" runat="server" OnClick="imgbtnDL_Click"></asp:LinkButton>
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
                <asp:Button ID="btnShowPopup" runat="server" Style="display: none" />
                <cc1:modalpopupextender id="ModalPopupExtender1" runat="server" targetcontrolid="btnShowPopup"
                    popupcontrolid="pnlpopup" cancelcontrolid="btnCancel" backgroundcssclass="modalBackground">
                </cc1:modalpopupextender>
                <asp:Panel ID="pnlpopup" runat="server" CssClass="POPopup" Style="display: none">
                    <iframe id="frameeditexpanse" src="viewContractdetails.aspx" width="760px" height="450px"
                        runat="server" frameborder="0"></iframe>
                    <div class="popup_Buttons" style="display: none">
                        <input id="btnOkay" type="button" value="Done" />
                        <input id="btnCancel" type="button" value="Cancel" />
                    </div>
                </asp:Panel>
            </tr>
            <tr>
                <td align="left">
                    <asp:Button ID="btnProcess" Visible="false" runat="server" Text="Process" OnClick="btnProcess_Click" />
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
