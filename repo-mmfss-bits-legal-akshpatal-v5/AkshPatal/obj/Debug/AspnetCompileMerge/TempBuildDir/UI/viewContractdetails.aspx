<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="viewContractdetails.aspx.cs"
    Inherits="AkshPatal.UI.viewContractdetails" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script language="javascript" type="text/javascript">
        function getbacktostepone() {
            window.location = "EditExpanse.aspx";
        }
        function onSuccess() {
            setTimeout(okay, 2000);
        }
        function onError() {
            setTimeout(getbacktostepone, 2000);
        }
        function okay() {
            window.parent.document.getElementById('btnOKPO').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCancel').click();

        }
        function ok() {
            window.parent.document.getElementById('btnCancelPO').click();
            window.parent.location.reload();
        }
        function HidePopup() {
            window.parent.document.getElementById('ModalPopupExtender3').hide();
            //$find('modalpopup').hide();
        }
        function HideModal()
        { parent.HideModal(); }

    </script>
</head>
<body style="background-position: center; background-color: White; margin: 0px 0px 0px 0px">
    <form id="form1" runat="server">
    <table width="100%" height="100%">
        <tr>
            <td align="center">
                <asp:Label ID="lblHeader" Font-Bold="true" runat="server"></asp:Label>
            </td>
            <td align="right">
                <div class="popup_Buttons">
                    <asp:LinkButton ID="btnCancelPO" ForeColor="Black" OnClientClick="cancel();" Text="Close"
                        type="button" runat="server" value="Cancel" />
                </div>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <asp:GridView ID="gvContractdtl" Width="100%" runat="server" Font-Names="verdana"
                    Font-Size="7pt">
                    <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878 "></HeaderStyle>
                    <Columns>
                    </Columns>
                </asp:GridView>
            </td>
        </tr>
    </table>
    </form>
</body>
</html>
