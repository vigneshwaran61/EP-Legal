<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CSOA.aspx.cs" Inherits="AkshPatal.UI.Notice.CSOA" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <table>
            <tr>
                <td>
                    Year
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:DropDownList ID="ddlYear" runat="server" AppendDataBoundItems="true">
                        <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                    </asp:DropDownList>
                </td>
                <td>
                </td>
                <td>
                    Month
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:DropDownList ID="ddlMonth" runat="server" AppendDataBoundItems="true">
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
                    <asp:DropDownList ID="ddlState" runat="server" AppendDataBoundItems="true">
                        <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                    </asp:DropDownList>
                </td>
                <td>
                </td>
                <td colspan="3">
                    <asp:Button ID="btnSubmit" runat="server" Text="Submit" OnClick="btnSubmit_Click" />
                </td>
            </tr>
            <tr>
                <td colspan="7">
                    <asp:Label ID="lblMsg" runat="server"></asp:Label>
                </td>
            </tr>
        </table>
    </div>
    </form>
</body>
</html>
