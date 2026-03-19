<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Lkp_Advocate.aspx.cs" Inherits="AkshPatal.Master.CommonSearch.Lkp_Advocate" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Employee List</title>
    <link href="../CSS/StyleSheet.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript">
        function done(ID, Code, Name) {
            //var myArgs = new Array();
            //myArgs[0] = ID;           
            //myArgs[1] = Code;
            //myArgs[2] = Name;                      

            //window.returnValue = myArgs;
            //window.close();

            var myArgs = new Array();
            myArgs[0] = ID;
            myArgs[1] = Code;
            myArgs[2] = Name;

            window.self.opener.document.getElementById('ContentPlaceHolder2_hdn_Type').value = myArgs[0];
            window.self.opener.document.getElementById('ContentPlaceHolder2_hdn_Code').value =  myArgs[1];
            window.self.opener.document.getElementById('ContentPlaceHolder2_txtEntity').value = myArgs[2];

            window.returnValue = myArgs;
            window.close();
        }

    </script>
    <base target="_self" />
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <table width="100%" align="center">
                <tr>
                    <td align="center" colspan="7">
                        <asp:Label ID="lblMsg" runat="server" CssClass="Label" ForeColor="Red"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="center" colspan="7">
                        <asp:Label ID="lblSearchType" Visible="false" Font-Bold="true" runat="server" CssClass="Label"
                            ForeColor="blue"></asp:Label>
                    </td>
                    <%-- <td align ="center"  colspan ="4">
    <asp:Label ID="lblMsg" runat ="server" CssClass="Common" ForeColor ="Red" ></asp:Label>
    </td>--%>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label1" Font-Names="Verdana" Font-Size="8pt" runat="server" Text="Search Type"></asp:Label>
                    </td>
                    <td style="font-family: Verdana; font-size: 8pt">:
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlSearchType" Font-Names="Verdana" Font-Size="8pt" runat="server">
                            <asp:ListItem Value="0">--Please Select--</asp:ListItem>
                            <asp:ListItem Value="1">Code</asp:ListItem>
                            <asp:ListItem Value="2">Name</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td>
                        <asp:Label ID="Label2" Font-Names="Verdana" Font-Size="8pt" runat="server" Text="Search Text"></asp:Label>
                    </td>
                    <td>:
                    </td>
                    <td>
                        <asp:TextBox ID="txtSearchText" Font-Names="Verdana" Font-Size="8pt" runat="server"></asp:TextBox>
                    </td>
                    <td>
                        <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" />
                    </td>
                </tr>
            </table>
            <br />
            <br />
            <center>
                <asp:GridView ID="gvEmpList" Font-Names="verdana" AutoGenerateColumns="false" Font-Size="7pt"
                    Height="100%" Width="80%" runat="server">
                    <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878 "></HeaderStyle>
                    <Columns>
                        <asp:TemplateField HeaderStyle-Width="5%" HeaderText="Select">
                            <ItemTemplate>
                                <%--<input type="radio" id="Button1" onclick="done('<%#Eval("Code") %>','<%# Eval("Name") %>','<%# Eval("Type") %>')"--%>
                                <input type="radio" id="Button1" onclick="done('<%# Eval("ID") %>','<%#Eval("Code") %>','<%# Eval("Name") %>')"
                                    value="Select" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderStyle-Width="19%" Visible="false" HeaderText="ID">
                            <ItemTemplate>
                                <asp:Label ID="lblEmpid" runat="server" Text='<%#Eval("ID") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderStyle-Width="19%" Visible="true" HeaderText="CODE">
                            <ItemTemplate>
                                <asp:Label ID="lblEmpid" runat="server" Text='<%#Eval("Code") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderStyle-Width="19%" HeaderText="NAME">
                            <ItemTemplate>
                                <asp:Label ID="lblEmpid" runat="server" Text='<%#Eval("Name") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <%-- <asp:TemplateField HeaderStyle-Width="19%" HeaderText="Company Name">
                        <ItemTemplate>
                            <asp:Label ID="lblCompanyName" runat="server" Text='<%#Eval("CompanyName") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>--%>
                    </Columns>
                </asp:GridView>
            </center>
        </div>
    </form>
</body>
</html>
