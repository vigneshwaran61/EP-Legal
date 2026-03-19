<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/AkshPatal.Master" AutoEventWireup="true"
    CodeBehind="UploadFile.aspx.cs" Inherits="AkshPatal.Transaction.CaseTracking.UploadFile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <script type="text/javascript">
        document.onkeyup = Esc;
        function Esc() {
            var KeyID = event.keyCode;
            if (KeyID == 27) {
                if ($find("ShowBranchPopup")) {
                    $find("ShowBranchPopup").hide();
                }

            }
        }
        function FnKeyPress(sender, e) {
            var curkey = e.which || e.keyCode;
            if (curkey == 13) {
                __doPostBack(sender.id, "");
                return false;
            }
        }
        function clearAll() {
            document.getElementById('ContentPlaceHolder1_txtCourtName').value = "";
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:Panel runat="server" ID="panDMS" Visible="true">
        <table border="0" cellpadding="0" cellspacing="0" width="100%">
            <tr>
                <td>
                    <table align="center" style="border: 1px solid #787878" width="90%">
                        <tr>
                            <td valign="middle" align="right" style="width: 18%;">
                                <asp:Label ID="lblContract" runat="server" CssClass="td_Subtitle" Text="Contract Number"></asp:Label>
                            </td>
                            <td align="center" width="3%">
                                :
                            </td>
                            <td align="left" width="79%">
                                &nbsp;<asp:TextBox ID="txtContract" runat="server" CssClass="Text" Width="150px"
                                    onkeypress="return clearAll()" MaxLength="20"></asp:TextBox>
                                <span style="color: Red">*</span>&nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                                <asp:Button ID="btnGetData" runat="server" CssClass="button" Text="Get Data" OnClick="btnGetData_Click"
                                    Width="97px" />
                            </td>
                        </tr>
                        <tr>
                            <td valign="middle" align="right" style="width: 18%;">
                                <asp:Label ID="Label3" runat="server" CssClass="td_Subtitle" Text="Document Type"></asp:Label>
                            </td>
                            <td align="center" width="3%">
                                :
                            </td>
                            <td align="left" width="79%">
                                &nbsp;<asp:DropDownList ID="ddlType" runat="server" Width="150px" CssClass="DropWondStyle"
                                    Enabled="False">
                                    <asp:ListItem Value="0" Text="--Please Select--"></asp:ListItem>
                                    <asp:ListItem Value="I" Text="Intrim Order"></asp:ListItem>
                                    <asp:ListItem Value="F" Text="Final Order"></asp:ListItem>
                                </asp:DropDownList>
                                <span style="color: Red">*</span>
                            </td>
                        </tr>
                        <tr runat="server" id="trDMSUpload">
                            <td colspan="3">
                                <table width="100%">
                                    <tr>
                                        <td valign="middle" align="right" style="width: 18%;" class="td_Subtitle">
                                            Case Number
                                        </td>
                                        <td align="center" width="3%">
                                            :
                                        </td>
                                        <td align="left" width="79%">
                                            &nbsp;<asp:DropDownList ID="ddlCaseNumber" runat="server" Width="150px" CssClass="DropWondStyle"
                                                AutoPostBack="True" Enabled="False" OnSelectedIndexChanged="ddlCaseNumber_SelectedIndexChanged">
                                                <asp:ListItem Value="0" Text="--Please Select--"></asp:ListItem>
                                            </asp:DropDownList>
                                            <span style="color: Red">*</span>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="middle" align="right" style="width: 18%;" class="td_Subtitle">
                                            Court Name
                                        </td>
                                        <td align="center" width="3%">
                                            :
                                        </td>
                                        <td align="left" width="79%">
                                            &nbsp;<asp:TextBox ID="txtCourtName" runat="server" CssClass="Text" Width="246px"
                                                MaxLength="20" Enabled="False"></asp:TextBox>
                                            <%--<span style="color: Red">*</span>--%>
                                        </td>
                                    </tr>
                                    <tr valign="top">
                                        <td valign="middle" align="right" style="width: 18%;" class="td_Subtitle">
                                            Remark
                                        </td>
                                        <td align="center" width="3%">
                                            :
                                        </td>
                                        <td align="left" width="79%">
                                            &nbsp;<asp:TextBox ID="txtRemark" TextMode="MultiLine" Style="resize: none" runat="server"
                                                CssClass="Text" Width="246px" Rows="3"></asp:TextBox>
                                            <%--<span style="color: Red">*</span>--%>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="middle" align="right" style="width: 18%;" class="td_Subtitle">
                                            Select File
                                        </td>
                                        <td align="center" width="3%">
                                            :
                                        </td>
                                        <td align="left" width="79%">
                                            <asp:FileUpload ID="fileUpload" runat="server" />
                                            <span style="color: Red">*</span>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="middle" align="right" style="width: 18%;">
                                            <asp:Button ID="btnView" runat="server" CssClass="button" OnClick="btnView_Click"
                                                Text="View" Width="100px" />
                                        </td>
                                        <td align="center" width="3%">
                                            &nbsp;
                                        </td>
                                        <td align="left" width="79%">
                                            <asp:Button ID="Upload" runat="server" CssClass="button" OnClick="Upload_Click" Text="Upload"
                                                Width="100px" />
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </asp:Panel>
</asp:Content>
