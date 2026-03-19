<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="LookUp.aspx.cs" Inherits="AkshPatal.Master.CommonSearch.LookUp" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<base target ="_self" />
<head runat="server">
    <title></title>
    <script type="text/javascript">
        function done(Code, Name) {
            var myArgs = new Array();
            myArgs[0] = Code;
            myArgs[1] = Name;

            window.returnValue = myArgs;
            window.close();
        }       
      
    </script>
    <link href="../../CSS/Style.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <table width="100%" align="center" class="td_Subtitle">
            <tr>
                <td class="td_Subtitle" align="center" colspan="7">
                    <asp:Label ID="lblMsg" runat="server" ForeColor="Red"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="td_Subtitle">
                    <asp:Label ID="Label1" runat="server" Text="Search Type"></asp:Label>
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:DropDownList ID="ddlSearchType" CssClass="DropWondStyle" runat="server">
                        <asp:ListItem Value="0">--Please Select--</asp:ListItem>
                        <asp:ListItem Value="1">Code</asp:ListItem>
                        <asp:ListItem Value="2">Name</asp:ListItem>
                    </asp:DropDownList>
                </td>
                <td class="td_Subtitle">
                    <asp:Label ID="Label2" runat="server" Text="Search Text"></asp:Label>
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:TextBox ID="txtSearchText" CssClass="Text" runat="server"></asp:TextBox>
                </td>
                <td class="td_Subtitle">
                    <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" />
                </td>
            </tr>
        </table>
        <br />
        <br />
        <center>
            <asp:GridView ID="gvCaseStage" Font-Names="verdana" AutoGenerateColumns="false" Font-Size="7pt"
                Height="100%" Width="80%" runat="server">
                <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878 "></HeaderStyle>
                <Columns>
                    <asp:TemplateField HeaderStyle-Width="5%" HeaderText="SELECT">
                        <ItemTemplate>
                            <input type="radio" id="Button1" onclick="done('<%# Eval("Code") %>','<%# Eval("Name") %>')"
                                value="Select" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <%--<asp:TemplateField HeaderStyle-Width="19%" Visible="false" HeaderText="ID">
                        <ItemTemplate>
                            <asp:Label ID="lblCaseStageId" runat="server" Text='<%#Eval("Seq") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>--%>
                    <asp:TemplateField HeaderStyle-Width="19%" HeaderText="CODE">
                        <ItemTemplate>
                            <asp:Label ID="lblCaseStageCode" runat="server" Text='<%#Eval("Code") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderStyle-Width="19%" HeaderText="CASE STAGE NAME">
                        <ItemTemplate>
                            <asp:Label ID="lblCaseStageName" runat="server" Text='<%#Eval("Name") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </center>
    </div>
    </form>
</body>
</html>
