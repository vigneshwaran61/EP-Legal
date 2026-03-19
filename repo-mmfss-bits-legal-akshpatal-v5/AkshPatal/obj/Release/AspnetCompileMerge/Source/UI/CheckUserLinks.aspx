<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CheckUserLinks.aspx.cs"
    MasterPageFile="~/MasterPage/AkshPatal.Master" Inherits="AkshPatal.UI.CheckUserLinks" %>



<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <style type="text/css">
        .Label1
        {
            font-family: Verdana;
            margin: 0px;
            font-size: 12px;
        }
        .header
        {
            text-align: center;
        }
        .leaf
        {
            font-family: Verdana;
            color: Black;
            font-size: 10pt;
            font-weight: normal;
        }
        .parent
        {
            font-family: Verdana;
            
        }
    </style>
    <script language="javascript" type="text/javascript">
        function ResourcePopup(obj) {
            var myArgs = new Array();
            var winSettings = "dialogLeft:380px ;dialogTop:160px;center:yes;resizable:no;dialogHeight:500px;dialogWidth:920px";
            var myArgs = window.showModalDialog("../../Master/CommonSearch/Lkp_Employee.aspx", myArgs, winSettings);
            if (myArgs == null) {

            }
            else {

                document.getElementById('ContentPlaceHolder1_txtEntityID').value = myArgs[1];
                document.getElementById('ContentPlaceHolder1_hdn_Code').value = myArgs[0];
                document.getElementById('ContentPlaceHolder1_hdn_Type').value = myArgs[2];
                document.getElementById("<%=txtEntityID.ClientID %>").disabled = false;


            }
        }
    </script>
    <asp:Panel ID="Panel1" GroupingText="Filter Criteria" Font-Size="8pt" Font-Names="Verdana"
        Style="background-color: White" Width="60%" runat="server">
        <table>
            <tr>
                <td colspan="3">
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td class="Label1" >
                    Application
                </td>
                <td class="Label1">
                    :
                </td>
                <td class="Label1">
                    <asp:DropDownList ID="ddlApplication" runat="server"  AppendDataBoundItems="true"
                        OnSelectedIndexChanged="ddlApplication_SelectedIndexChanged">
                        <asp:ListItem Value="0" Text="--Please Select--"></asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td class="Label1">
                    Employee
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:TextBox ID="txtEntityID" Width="250px" Enabled="false" CssClass="Text" runat="server"></asp:TextBox>
                    <asp:LinkButton ID="lnkSelect" OnClientClick="ResourcePopup(this); return false;"
                        Text="Select" runat="server" OnClick="lnkSelect_Click" />
                    <asp:HiddenField ID="hdn_Code" runat="server" />
                    <asp:HiddenField ID="hdn_Type" runat="server" />
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" />
                </td>
            </tr>
            <tr>
                <td colspan="3">
                    &nbsp;
                </td>
            </tr>
        </table>
    </asp:Panel>
    <br />
    <asp:Panel ID="pnlLinkDetails" GroupingText="Link Details" Font-Size="8pt" Font-Names="Verdana"
        Style="background-color: White" Width="60%" runat="server">
    <table>
        <tr>
            <td>
                <asp:TreeView ID="tvMenues" runat="server" BackColor="#fff8c4" Font-Size="10pt" Font-Bold="true"
                    LeafNodeStyle-CssClass="leaf" ParentNodeStyle-CssClass="parent">
                </asp:TreeView>
            </td>
        </tr>
    </table>
    </asp:Panel>
</asp:Content>
