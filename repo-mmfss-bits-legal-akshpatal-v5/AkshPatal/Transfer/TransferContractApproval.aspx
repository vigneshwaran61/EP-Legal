<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TransferContractApproval.aspx.cs" Inherits="AkshPatal.Transfer.TransferContractApproval" MasterPageFile="~/MasterPage/AkshPatal.Master"%>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <style type="text/css">
        .hide {
            display: none;
        }

        #gridcmn {
            width: 900px;
            overflow-x: scroll;
        }
    </style>
    <script type="text/javascript" src='<%=ResolveClientUrl("~/j/jquery.min.js")%>'></script>
    <script src='<%=ResolveClientUrl("~/j/jquery-ui.min.js") %>' type="text/javascript"></script>
    <link href='<%=ResolveClientUrl("~/j/jquery-ui.css")%>' rel="stylesheet" type="text/css" />
    <script type="text/javascript">
        $(document).ready(function () {
            $('#dvModelPopup').dialog({
                autoOpen: false,
                modal: true,
                width: 920,
                height: 500,
                center: true,
                top: 160,
                left: 380,
                resizable: false
            });
        });
        $(function () {
            $('.search_textbox').each(function (i) {
                $(this).quicksearch("[id*=gvDataContract1] tr:not(:has(th))", {
                    'testQuery': function (query, txt, row) {
                        return $(row).children(":eq(" + i + ")").text().toLowerCase().indexOf(query[0].toLowerCase()) != -1;
                    }
                });
            });
        });
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
        });
        $(function () {
            $('.search_textbox').each(function (i) {
                $(this).quicksearch("[id*=grdEmp] tr:not(:has(th))", {
                    'testQuery': function (query, txt, row) {
                        return $(row).children(":eq(" + i + ")").text().toLowerCase().indexOf(query[0].toLowerCase()) != -1;
                    }
                });
            });
        });
        function StartProgressBar() {
            var myExtender = $find('ShowPopup');
            myExtender.show();
            return true;
        }

        function ClearMsg() {
            var txtCont = document.getElementById('<%= Page.Master.FindControl("form1").FindControl("lblErrormsg").ClientID %>');
            txtCont.innerText = "";

        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:Panel ID="pnl_LotUpload" runat="server" Visible="true" Width="100%" align="left">
        <table width="90%">
            <tr>
                <td>

                    <fieldset style="width: 100%">
                        <legend class="LegandText">Search Criteria</legend>
                        <table>
                            <tr>
                                <td class="td_Subtitle" align="left" valign="top">Select Search Type
                                </td>
                                <td class="td_Subtitle" align="left" valign="top">:
                                </td>
                                <td align="left">
                                    <asp:DropDownList ID="ddlSearch" CssClass="DropWondStyle" runat="server">
                                        <asp:ListItem Value="0">------Select------</asp:ListItem>
                                        <asp:ListItem Value="1">Transfer Contract Code</asp:ListItem>
                                        <asp:ListItem Value="2">Proceeding Name</asp:ListItem>
                                        <asp:ListItem Value="3">From Advocate</asp:ListItem>
                                        <asp:ListItem Value="4">To Advocate</asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                                <td align="left">&nbsp&nbsp&nbsp 
                                    <asp:TextBox ID="txtSearch" CssClass="Text" runat="server"></asp:TextBox>
                                </td>
                            </tr>

                        </table>
                    </fieldset>
                </td>

            </tr>

            <tr>
                <td>
                    <br />
                    <br />
                    <div id="gridcmn" runat="server" style="width: 1000px; overflow-x: auto;">
                    <asp:GridView ID="gvDataContract1" ShowHeader="true"
                        AllowPaging="True"
                        PageSize="25"
                        AutoGenerateColumns="False"
                        CellPadding="4" CssClass="GridStyle" Font-Names="Verdana"
                        Font-Size="8pt"
                        Width="100%" runat="server" EmptyDataText="No data found" OnPageIndexChanging="gvDataContract1_PageIndexChanging">
                        <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878" Height="30px" CssClass="HeaderFreez"></HeaderStyle>
                        <RowStyle Wrap="true" />
                        <Columns>
                            <asp:TemplateField AccessibleHeaderText="View">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkBtn" runat="server" CommandArgument='<%# Eval("f_contrans_hdr_seq_id") %>'
                                       onClick="lnkBtn_Click">Action                                        
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:BoundField HeaderText="ID" DataField="f_contrans_hdr_seq_id" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField HeaderText="TransformFrom" DataField="f_transformfrom" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField HeaderText="TransformTo" DataField="f_transformto" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField HeaderText="ProceedingName" DataField="f_ProceedingName" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField HeaderText="TransferDate" DataField="f_contrans_date" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField HeaderText="State" DataField="f_contrans_State" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField HeaderText="Status" DataField="f_contrans_Status" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField HeaderText="Created By" DataField="CreatedBy" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField HeaderText="Created Date" DataField="CreatedDate" ItemStyle-HorizontalAlign="Center" />
                        </Columns>
                        <FooterStyle ForeColor="White"
                            Font-Bold="True"
                            BackColor="#787878" />
                        <PagerStyle ForeColor="White"
                            Font-Bold="True"
                            BackColor="#787878" HorizontalAlign="Center" />
                        <RowStyle CssClass="rowHover"></RowStyle>
                        <SelectedRowStyle Font-Bold="True" />
                    </asp:GridView>
                        </div>
                </td>
            </tr>

        </table>
    </asp:Panel>
</asp:Content>