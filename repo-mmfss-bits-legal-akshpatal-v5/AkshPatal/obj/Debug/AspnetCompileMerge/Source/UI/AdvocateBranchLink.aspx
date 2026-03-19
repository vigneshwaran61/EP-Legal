<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/LegalEmpolyee.Master"
    AutoEventWireup="true" CodeBehind="AdvocateBranchLink.aspx.cs" Inherits="AkshPatal.UI.AdvocateBranchLink" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="../CSS/StyleSheet.css" rel="stylesheet" type="text/css" />
    <script language="javascript" type="text/javascript">
        function PopupAssignedResource(obj) {         
            //var myArgs = new Array();
            //var winSettings = "center:yes;resizable:no;dialogHeight:500px;dialogWidth:700px;";
            //var myArgs = window.showModalDialog("../CommonSearch/Lkp_Advocate.aspx", myArgs, winSettings); 
            var myArgs = new Array();
            var winSettings = "center:yes;resizable:no;dialogHeight:500px;dialogWidth:700px;";
            var myArgs = window.open("../../Master/CommonSearch/Lkp_Advocate.aspx", "", "width=700,height=500,top=200,left=300");
            //if (myArgs == null) {
            //}
            //else {
            //    document.getElementById('ContentPlaceHolder2_hdn_Type').value = myArgs[0];
            //    document.getElementById('ContentPlaceHolder2_hdn_Code').value = myArgs[1];
            //    document.getElementById('ContentPlaceHolder2_txtEntity').value = myArgs[2];
            //}
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <asp:Panel ID="panel1" runat="server">
        <table width="100%">
            <tr>
                <td style="width: 20%" class="Label">
                    Advocate Name
                </td>
                <td style="width: 1%" class="Label">
                    :
                </td>
                <td style="width: 35%">
                    <asp:TextBox ID="txtEntity" Width="150px" runat="server" CssClass="Text">
                    </asp:TextBox>
                    <asp:LinkButton ID="lnkSelect" OnClientClick="PopupAssignedResource(this); return false;"
                        Text="Select" runat="server" CssClass="Label" />
                    <asp:HiddenField ID="hdn_Type" runat="server" />
                    <asp:HiddenField ID="hdn_Code" runat="server" />
                </td>
                <td>
                    <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" />
                </td>
            </tr>
           <tr>
                <td style="width: 20%" class="Label">
                    State
                </td>
                <td style="width: 1%" class="Label">
                    :
                </td>
                <td style="width: 35%">
                    <asp:DropDownList ID="ddl_State" runat="server">
                    </asp:DropDownList>
                </td>
                <td>
                   
                </td>
            </tr>
            
            <tr>
                <td colspan="4">
                    <asp:Button ID="btnSave" Visible="false" runat="server" Text="Save" OnClick="btnSave_Click" />
                    &nbsp;&nbsp;
                    <asp:Button ID="btnCancel" Visible="false" runat="server" Text="Cancel" OnClick="btnCancel_Click" />
                </td>
            </tr>
        </table>
    </asp:Panel>
    <asp:Panel ID="id1" runat="server">
        <table width="100%">
            <tr valign="top">
                <td style="width: 45%">
                    <asp:GridView ID="gvStateAll" Font-Names="verdana" Font-Size="7pt" AutoGenerateColumns="false"
                        DataKeyNames="JuriID" Visible="false" Width="100%" runat="server">
                        <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878 "></HeaderStyle>
                        <Columns>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:CheckBox runat="Server" ID="chkSelect" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="JuriID" HeaderText="Juridiction Code" />
                            <asp:BoundField DataField="JuriDesc" HeaderText="Juridiction Desc" />
                            <asp:TemplateField Visible="false">
                                <ItemTemplate>
                                    <%--<asp:Label ID="lblStateSnCd" runat="server" Text='<%# Bind("stateSNCd") %>'></asp:Label>--%>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </td>
                <td valign="top" align="center" style="width: 10%">
                    <asp:Button ID="btnAdd" runat="server" Text=">>" Width="60px" Visible="false" OnClick="btnAdd_Click" />
                    <br />
                    <br />
                    <asp:Button ID="btnRemove" runat="server" Text="<<" Width="60px" Visible="false"
                        OnClick="btnRemove_Click" />
                </td>
                <td style="width: 45%">
                    <asp:GridView ID="gvStateRight" DataKeyNames="JuriID" Font-Names="verdana" Font-Size="7pt"
                        AutoGenerateColumns="false" Visible="false" Width="100%" runat="server">
                        <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878 "></HeaderStyle>
                        <Columns>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:CheckBox runat="Server" ID="chkSelect" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="JuriID" HeaderText="Juridiction Code" />
                            <asp:BoundField DataField="JuriDesc" HeaderText="Juridiction Desc" />
                            <%--<asp:BoundField DataField="stateSNCd" Visible="false" HeaderText="state SNCd" />--%>
                        </Columns>
                    </asp:GridView>
                </td>
            </tr>
        </table>
    </asp:Panel>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
