<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/AkshPatal.Master" AutoEventWireup="true" CodeBehind="CommonSearchs.aspx.cs" Inherits="AkshPatal.Master.CommonSearchs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <style type="text/css">
        .HeaderFreez {
            position: relative;
            top: expression(this.offsetParent.scrollTop);
            z-index: 10;
        }
    </style>
    <script type="text/javascript">
        $(document).ready(function () {
        });
        $(function () {
            $('.search_textbox').each(function (i) {
                $(this).quicksearch("[id*=gvpending] tr:not(:has(th))", {
                    'testQuery': function (query, txt, row) {
                        return $(row).children(":eq(" + i + ")").text().toLowerCase().indexOf(query[0].toLowerCase()) != -1;
                    }
                });
            });
            $('.search_textbox').each(function (i) {
                $(this).quicksearch("[id*=gvData] tr:not(:has(th))", {
                    'testQuery': function (query, txt, row) {
                        return $(row).children(":eq(" + i + ")").text().toLowerCase().indexOf(query[0].toLowerCase()) != -1;
                    }
                });
            });
        });
    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <table width="100%">

        <tr>
            <td>

                <fieldset>
                    <legend class="LegandText">Search Criteria</legend>
                    <table>
                        <tr>
                            <td></td>
                            <td valign="top" align="left" class="td_Subtitle" id="Branchlabel" visible="false" runat="server">Jurisdiction Branch 
                            </td>
                            <td valign="top" align="left" id="Branchlabel1" runat="server" visible="false">:
                            </td>
                            <td valign="top" id="Branchlabel2" runat="server" visible="false">
                                <asp:DropDownList ID="ddlouJuriBranch" TabIndex="1" runat="server" Width="130px"
                                    AppendDataBoundItems="true" CssClass="DropWondStyle">
                                    <asp:ListItem Value="" Text="--Select--"></asp:ListItem>
                                </asp:DropDownList>
                            </td>
                            <td valign="top" align="left" class="td_Subtitle"></td>
                            <%--     <td valign="top" align="left"></td>
                            <td valign="top"></td>--%>

                            <td class="td_Subtitle" align="left" valign="top">Select Search Type
                            </td>
                            <td class="td_Subtitle" align="left" valign="top">:
                            </td>
                            <td align="left">
                                <asp:DropDownList ID="ddlSearch" CssClass="DropWondStyle" runat="server">
                                    <asp:ListItem Value="0">------Select------</asp:ListItem>
                                    <asp:ListItem Value="1">Contract Number</asp:ListItem>
                                    <asp:ListItem Value="2">Case Number</asp:ListItem>
                                    <asp:ListItem Value="3">CNR Number</asp:ListItem>
                                    <asp:ListItem Value="4">Court Case Number</asp:ListItem>
                                </asp:DropDownList>
                            </td>
                            <td class="td_Subtitle" align="left" valign="top">Search Refernce Number
                            </td>
                            <td class="td_Subtitle" align="left" valign="top">:
                            </td>
                            <td align="left">&nbsp&nbsp&nbsp 
                                <asp:TextBox ID="txtSearch" CssClass="Text" runat="server"></asp:TextBox>
                            </td>
                            <td align="right">
                                <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="button"
                                    Width="80px" OnClick="btnSearch_Click" />
                            </td>
                        </tr>

                    </table>
                </fieldset>
            </td>

        </tr>

        <tr>View
            <td>
                <br />
                <br />

                <asp:GridView ID="gvpending" runat="server" CssClass="GridStyle" Font-Names="Verdana" 
                    Font-Size="8pt" Width="100%" AutoGenerateColumns="False" EmptyDataText="No Data Found"
                    OnDataBound="OnDataBound" OnRowCommand="gvpending_RowCommand1" OnPageIndexChanging="gvpending_PageIndexChanging" AllowPaging="True"  PageSize="25">
                    <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878" Height="30px" CssClass="HeaderFreez"></HeaderStyle>

                    <RowStyle Wrap="true" />
                    <Columns>
                        <asp:TemplateField HeaderText="Case No">
                            <ItemTemplate>
                                <asp:LinkButton ID="lbtnaction" runat="server" Enabled='<%# Eval("Case No").ToString() == "" ? false : true %>' CommandArgument='<%# Eval("Case No")  %>' CssClass="LinkButton" CommandName=""><%# Eval("Case No")  %></asp:LinkButton>
                                <asp:HiddenField ID="DocFilePath" Value='<%#Eval("Case No") %>' runat="server" />
                                <asp:HiddenField ID="ContractNo" Value='<%#Eval("Contract No") %>' runat="server" />
                                <asp:HiddenField ID="f_CASeTransaction_seq" Value='<%#Eval("f_CASeTransaction_seq") %>' runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Customer Name">
                            <ItemTemplate>
                                <asp:Label ID="lblReqNo" Text='<%#Eval("Customer Name") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Contract No">
                            <ItemTemplate>
                                <asp:Label ID="lblReqEntityID" Text='<%#Eval("Contract No") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="CNR Number" ItemStyle-Wrap="true">
                            <ItemTemplate>
                                <asp:Label ID="lblReqEntityName" Text='<%#Eval("CNR Number") %>' runat="server"></asp:Label>
                            </ItemTemplate>

                            <ItemStyle Wrap="True"></ItemStyle>
                        </asp:TemplateField>
                    </Columns>
                    <PagerSettings FirstPageText="First" LastPageText="Last"
                        Mode="NumericFirstLast" NextPageText="Next" PreviousPageText="Previous" />
                </asp:GridView>

                <asp:GridView ID="gvData" runat="server" CssClass="GridStyle" Font-Names="Verdana"
                    Font-Size="8pt" Width="100%" AutoGenerateColumns="False" EmptyDataText="No Data Found"
                    OnDataBound="OnDataBound" OnRowCommand="gvData_RowCommand" OnPageIndexChanging="gvData_PageIndexChanging" AllowPaging="True" PageSize="25">
                    <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878" Height="30px" CssClass="HeaderFreez"></HeaderStyle>

                    <RowStyle Wrap="true" />
                    <Columns>
                        <asp:TemplateField HeaderText="Case No">
                            <ItemTemplate>
                                <asp:LinkButton ID="lbtnaction" runat="server" Enabled='<%# Eval("Case No").ToString() == "" ? false : true %>' CommandArgument='<%# Eval("Case No")  %>' CssClass="LinkButton" CommandName="View"><%# Eval("Case No")  %></asp:LinkButton>
                                <asp:HiddenField ID="DocFilePath" Value='<%#Eval("Case No") %>' runat="server" />
                                <asp:HiddenField ID="ContractNo" Value='<%#Eval("Contract No") %>' runat="server" />
                                <asp:HiddenField ID="f_CASeTransaction_seq" Value='<%#Eval("f_CASeTransaction_seq") %>' runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Company Name">
                            <ItemTemplate>
                                <asp:Label ID="lblReqNo" Text='<%#Eval("Company Name") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Contract No">
                            <ItemTemplate>
                                <asp:Label ID="lblReqEntityID" Text='<%#Eval("Contract No") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="CNR Number" ItemStyle-Wrap="true">
                            <ItemTemplate>
                                <asp:Label ID="lblReqEntityName" Text='<%#Eval("CNR Number") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </td>
        </tr>

    </table>
</asp:Content>
