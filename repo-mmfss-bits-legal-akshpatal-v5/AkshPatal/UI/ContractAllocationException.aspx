<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/LegalEmpolyee.Master"
    AutoEventWireup="true" CodeBehind="ContractAllocationException.aspx.cs" Inherits="AkshPatal.UI.ContractAllocationException" %>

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
            min-width: 550px;
            min-height: 100px;
            background: white;
            color: #5A0000;
        }
    </style>
    <script type="text/javascript" language="javascript">
        function AddConfirm() {

            var gvUnMapped = document.getElementById('<%= gvUNAExceptionalContract.ClientID %>');
            if (gvUnMapped.rows.length > 0) {

                for (i = 1; i < gvUnMapped.rows.length; i++) {
                    var inputs = gvUnMapped.rows[i].getElementsByTagName('input');
                    if (inputs[0].checked) {
                        if (confirm("Would you  like to  allocate selected contract ?") == true)
                            return true;
                        else
                            return false;
                    }
                }
            }

        }

        function RemoveConfirm() {

            var UnMapped = document.getElementById('<%= gvAExceptionalContract.ClientID %>');
            if (UnMapped.rows.length > 0) {

                for (i = 1; i < UnMapped.rows.length; i++) {
                    var inputs = UnMapped.rows[i].getElementsByTagName('input');
                    if (inputs[0].checked) {
                        if (confirm("Would you  like to remove selected contract ?") == true)
                            return true;
                        else
                            return false;
                    }
                }
            }
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table width="100%" class="Text">
                <tr>
                    <td colspan="4" align="center">
                        <asp:Label ID="lblMessage" Font-Size="Small" runat="server" ForeColor="Blue"></asp:Label>
                    </td>
                </tr>
                <tr valign="top">
                    <td style="width: 10%;" align="left">
                        Month
                    </td>
                    <td style="width: 20%;">
                        <asp:DropDownList CssClass="DropWondStyle" Enabled="false" DataTextField="f_Month"
                            DataValueField="f_Month_No" AppendDataBoundItems="true" runat="server" ID="ddlMonth"
                            AutoPostBack="true" TabIndex="0">
                            <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td style="width: 10%;" align="left">
                        Year
                    </td>
                    <td style="width: 60%;">
                        <asp:DropDownList CssClass="DropWondStyle" Enabled="false" TabIndex="1" AppendDataBoundItems="true"
                            AutoPostBack="true" DataTextField="f_Year" DataValueField="f_Year_No" runat="server"
                            ID="ddlYear">
                            <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td align="left">
                        State
                    </td>
                    <td>
                        <asp:DropDownList CssClass="DropWondStyle" AppendDataBoundItems="true" DataValueField="StateCode"
                            AutoPostBack="true" DataTextField="StateName" ID="ddlState" runat="server" OnSelectedIndexChanged="ddlState_SelectedIndexChanged">
                        </asp:DropDownList>
                    </td>
                    <td align="left">
                        Branch List
                    </td>
                    <td>
                        <asp:DropDownList CssClass="DropWondStyle" AutoPostBack="true" DataTextField="BranchName"
                            DataValueField="BranchCode" ID="ddlbranchlist" runat="server" OnSelectedIndexChanged="ddlbranchlist_SelectedIndexChanged">
                            <asp:ListItem Text="--Select Branch--" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td align="left">
                        Select Employee
                    </td>
                    <td>
                        <asp:DropDownList CssClass="DropWondStyle" DataValueField="SapCode" AutoPostBack="true"
                            DataTextField="EmpName" ID="ddlemployee" runat="server">
                            <asp:ListItem Value="0" Text="--Select Employee--"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td colspan="2">
                        <asp:Button ID="btnProcess" runat="server" Text="Process" OnClick="btnProcess_Click" />
                    </td>
                </tr>
                <tr>
                    <td colspan="4" align="right">
                        &nbsp;
                    </td>
                </tr>
                <tr>
                    <td colspan="4" align="center" valign="top">
                        <table width="100%">
                            <tr valign="top">
                                <td style="width: 50%;">
                                    <fieldset id="FieldsetUNAExceptionalContract" runat="server" visible="false">
                                        <legend>Un Allocated Contract List</legend>
                                        <asp:Panel ID="Panel1" Height="400px" Width="100%" ScrollBars="Auto" runat="server">
                                            <table width="100%">
                                                <tr>
                                                    <td colspan="2" valign="top">
                                                        <asp:GridView Width="100%" DataKeyNames="ContractNo" runat="server" AutoGenerateColumns="false"
                                                            ID="gvUNAExceptionalContract" Font-Names="verdana" Font-Size="7pt" EnableViewState="true">
                                                            <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878 "></HeaderStyle>
                                                            <Columns>
                                                                <asp:TemplateField>
                                                                    <ItemTemplate>
                                                                        <asp:CheckBox runat="Server" ID="chkSelect" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Exception Contract No">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblContractNo" Text='<%#Eval("ContractNo") %>' runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Exception Contract Name">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblContractName" Text='<%#Eval("ContractName") %>' runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Exception Contract Type">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblContractType" Text='<%#Eval("Contract Type") %>' runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                            </Columns>
                                                        </asp:GridView>
                                                    </td>
                                                </tr>
                                            </table>
                                        </asp:Panel>
                                    </fieldset>
                                </td>
                                <td valign="middle">
                                    <table>
                                        <tr>
                                            <td>
                                                <asp:Button ID="btn_Add" Width="50px" Visible="false" runat="server" Text=" >> "
                                                    OnClick="btn_Add_Click" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Button ID="btn_Remove" Width="50px" Visible="false" runat="server" Text=" << "
                                                    OnClick="btn_Remove_Click" />
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td style="width: 50%;">
                                    <fieldset id="FieldsetAExceptionalContract" runat="server" visible="false">
                                        <legend>Allocated Contract List</legend>
                                        <asp:Panel ID="Panel2" Height="400px" ScrollBars="Auto" runat="server">
                                            <table width="100%" height="100%">
                                                <tr>
                                                    <td colspan="2" valign="top">
                                                        <asp:GridView Width="100%" runat="server" DataKeyNames="ContractNo" AutoGenerateColumns="False"
                                                            Visible="true" ID="gvAExceptionalContract" Font-Names="verdana" Font-Size="7pt">
                                                            <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878 "></HeaderStyle>
                                                            <Columns>
                                                                <asp:TemplateField>
                                                                    <HeaderTemplate>
                                                                    </HeaderTemplate>
                                                                    <ItemTemplate>
                                                                        <asp:CheckBox runat="Server" ID="chkSelect" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Exception Contract No">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblContractNo" Text='<%# Eval("ContractNo") %>' runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Exception Contract Name">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblContractName" Text='<%# Eval("ContractName") %>' runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                            </Columns>
                                                        </asp:GridView>
                                                    </td>
                                                </tr>
                                            </table>
                                        </asp:Panel>
                                    </fieldset>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
            <asp:Button ID="btnShowPopup" runat="server" Style="display: none" />
            <ACKT:ModalPopupExtender ID="ModalPopupExtender1" runat="server" TargetControlID="btnShowPopup"
                PopupControlID="pnlpopup" CancelControlID="btnCancel" BackgroundCssClass="modalBackground">
            </ACKT:ModalPopupExtender>
            <asp:Panel ID="pnlpopup" runat="server" HorizontalAlign="Center" CssClass="POPopup"
                Style="display: none">
                <asp:Label Font-Size="9pt" ID="Label1" runat="server"></asp:Label>
                <table class="Label" style="background-color: White; width: 450px; height: 100%"
                    cellpadding="0" cellspacing="0">
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td align="center">
                            <asp:Label Font-Size="9pt" ID="lblvalidmsg" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td align="center">
                            <input id="btnCancel" type="button" style="display: none" value="OK" />
                            <asp:Button ID="btnOk" Text="OK" runat="server" OnClick="btnOk_Click" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
