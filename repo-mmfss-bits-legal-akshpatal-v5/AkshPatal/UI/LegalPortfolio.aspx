<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/LegalEmpolyee.Master"
    AutoEventWireup="true" CodeBehind="LegalPortfolio.aspx.cs" Inherits="AkshPatal.UI.LegalPortfolio" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="../CSS/StyleSheet.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        .style1
        {
            width: 12%;
        }
        .modalBackground
        {
            background-color: Gray; /*filter: alpha(opacity=80);
            opacity: 0.8;*/
            z-index: 10000;
        }
        .POPopup
        {
            min-width: 950px;
            min-height: 500px;
            background: white;
        }
        .style2
        {
            width: 3%;
        }
        .style3
        {
            width: 15%;
        }
        .trstyle
        {
            border: 1px solid black;
            border-collapse: collapse;
        }
        tr.top td
        {
            border-top: thin solid black;
        }
        tr.row td:first-child
        {
            border-left: thin solid black;
        }
        tr.row td:last-child
        {
            border-right: thin solid black;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:UpdatePanel ID="updateData" runat="server">
        <ContentTemplate>
            <asp:Panel ID="pSearch" Font-Bold="true" CssClass="Label" runat="server">
                <table class="Label" width="100%">
                    <tr>
                        <td colspan="5">
                            <asp:Label ID="lblCountryGroupTitle" Text="Country Group" runat="server" Font-Bold="true"></asp:Label>
                            <asp:Panel ID="pnlCountryGroup" Visible="false" runat="server" Width="100%">
                                <asp:GridView ID="gvCountryGroup" Width="100%" Font-Size="7pt" Font-Names="Verdana"
                                    AutoGenerateColumns="False" runat="server" OnRowCommand="gvCountryGroup_RowCommand">
                                    <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878"></HeaderStyle>
                                    <Columns>
                                        <asp:TemplateField HeaderText="Employee Name" HeaderStyle-Width="50%">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkCountryGroup" runat="server" Text='<%#Eval("EMPNAME") %>'
                                                    CommandName="Select"></asp:LinkButton>
                                                <%--<asp:Label ID="lblReqTypeName" Text='<%#Eval("EMPNAME") %>' runat="server"></asp:Label>--%>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="SapCode" HeaderStyle-Width="15%">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEMPID" Text='<%#Eval("EMPID") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Designation" HeaderStyle-Width="35%">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCOUNTRYDESC" Text='<%#Eval("COUNTRYDESC") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </asp:Panel>
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                    </tr>
                    <caption>
                        <tr id="TRCG_dtls" runat="server" class="trstyle" visible="false">
                            <td style="width: 3%;" class="trstyle">
                                <asp:Label ID="Label1" runat="server" CssClass="Label" Text="Name :"></asp:Label>
                            </td>
                            <td style="width: 15%;" class="trstyle">
                                <asp:Label ID="lblCGName_dtl" runat="server" CssClass="Label" Font-Bold="true"></asp:Label>
                            </td>
                            <td style="width: 3%;" class="trstyle">
                                <asp:Label ID="Label2" runat="server" CssClass="Label" Text="Sapcode :"></asp:Label>
                            </td>
                            <td style="width: 15%;" class="trstyle">
                                <asp:Label ID="lblCGSapcode_dtl" runat="server" CssClass="Label" Font-Bold="true"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                            </td>
                        </tr>
                        <tr>
                            <td>
                            </td>
                        </tr>
                        <tr id="TRZonal" runat="server" visible="false">
                            <td colspan="5">
                                <asp:Label ID="lblZonalManagertitle" runat="server" Font-Bold="true" Text="Zonal Manager"></asp:Label>
                                <asp:Panel ID="PnlZonalManager" runat="server" Width="100%">
                                    <asp:GridView ID="gvZonalManager" runat="server" AutoGenerateColumns="False" Font-Names="Verdana"
                                        Font-Size="7pt" OnRowCommand="gvZonalManager_RowCommand" Width="100%">
                                        <HeaderStyle BackColor="#787878" Font-Bold="True" ForeColor="White" />
                                        <Columns>
                                            <asp:TemplateField HeaderStyle-Width="50%" HeaderText="Employee Name">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkZonalManager" runat="server" CommandName="Select" Text='<%#Eval("EMPNAME") %>'></asp:LinkButton>
                                                    <%--<asp:Label ID="lblReqTypeName" Text='<%#Eval("EMPNAME") %>' runat="server"></asp:Label>--%>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderStyle-Width="15%" HeaderText="Sapcode">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSapcode" runat="server" Text='<%#Eval("EMPID") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderStyle-Width="35%" HeaderText="Designation">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDESIG_NAME" runat="server" Text='<%#Eval("DESIG_NAME") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="ZONE" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblZONE" runat="server" Text='<%#Eval("ZONE") %>' Visible="false"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </asp:Panel>
                            </td>
                        </tr>
                        <tr>
                            <td>
                            </td>
                        </tr>
                        <tr>
                            <td>
                            </td>
                        </tr>
                        <caption>
                            <br />
                            <tr id="TRZonalManager_dtls" runat="server" visible="false">
                                <td style="width: 3%;" class="trstyle">
                                    <asp:Label ID="Label4" runat="server" CssClass="Label" Text="Name :"></asp:Label>
                                </td>
                                <td style="width: 15%;" class="trstyle">
                                    <asp:Label ID="lblZonalManagerName_dtls" runat="server" CssClass="Label" Font-Bold="true"></asp:Label>
                                </td>
                                <td style="width: 3%;" class="trstyle">
                                    <asp:Label ID="Label3" runat="server" CssClass="Label" Text="Sapcode :"></asp:Label>
                                </td>
                                <td style="width: 15%;" class="trstyle">
                                    <asp:Label ID="lblZonalManagerSapcode_dtls" runat="server" CssClass="Label" Font-Bold="true"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                </td>
                            </tr>
                            <caption>
                                <br />
                                <tr id="TRZonalSubOrdinates" runat="server" visible="false">
                                    <td colspan="5">
                                        <asp:Label ID="lblSubOrdinatesTitle" runat="server" Font-Bold="true" Text="SubOrdinates"></asp:Label>
                                        <asp:Panel ID="PnlZonalSubOrdinates" runat="server" Height="150px" ScrollBars="Auto"
                                            Width="100%">
                                            <asp:GridView ID="gvZonalSubOrdinates" runat="server" AutoGenerateColumns="False"
                                                Font-Names="Verdana" Font-Size="7pt" OnRowCommand="gvZonalSubOrdinates_RowCommand"
                                                Width="100%">
                                                <HeaderStyle BackColor="#787878" Font-Bold="True" ForeColor="White" />
                                                <Columns>
                                                    <asp:TemplateField HeaderStyle-Width="50%" HeaderText="Employee Name">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="lnkZonalManager" runat="server" CommandName="Select" Text='<%#Eval("f_EmpNm") %>'></asp:LinkButton>
                                                            <%--<asp:Label ID="lblReqTypeName" Text='<%#Eval("EMPNAME") %>' runat="server"></asp:Label>--%>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderStyle-Width="50%" HeaderText="Sapcode">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblSapcode" runat="server" Text='<%#Eval("f_SAPCd") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </asp:Panel>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                    </td>
                                </tr>
                                <tr id="TRZonalSubOrdinates_dtls" runat="server" visible="false">
                                    <td style="width: 3%;" class="trstyle">
                                        <asp:Label ID="Label5" runat="server" CssClass="Label" Text="Name :"></asp:Label>
                                    </td>
                                    <td style="width: 15%;" class="trstyle">
                                        <asp:Label ID="lblZonalSubOrdName_dtls" runat="server" CssClass="Label" Font-Bold="true"></asp:Label>
                                    </td>
                                    <td style="width: 3%;" class="trstyle">
                                        <asp:Label ID="Label6" runat="server" CssClass="Label" Text="Sapcode :"></asp:Label>
                                    </td>
                                    <td style="width: 15%;" class="trstyle">
                                        <asp:Label ID="lblZonalSubOrdSapcode_dtls" runat="server" CssClass="Label" Font-Bold="true"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                    </td>
                                </tr>
                                <tr id="TRSubOrdinates_contacts" runat="server" visible="false">
                                    <td colspan="5">
                                        <asp:Label ID="lblContractsListTitle" runat="server" Font-Bold="true" Text="Contracts List"></asp:Label>
                                        <asp:Panel ID="Panel1" runat="server" Height="150px" ScrollBars="Auto" Width="100%">
                                            <asp:GridView ID="gvSubOrdinates_contacts" runat="server" AutoGenerateColumns="False"
                                                Font-Names="Verdana" Font-Size="7pt" OnRowCommand="gvSubOrdinates_contacts_RowCommand"
                                                Width="100%">
                                                <HeaderStyle BackColor="#787878" Font-Bold="True" ForeColor="White" />
                                                <Columns>
                                                    <asp:TemplateField HeaderStyle-Width="50%" HeaderText="Contract No">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="lnkContractNo" runat="server" CommandName="Select" Text='<%#Eval("f_ContractCd") %>'></asp:LinkButton>
                                                            <%--<asp:Label ID="lblReqTypeName" Text='<%#Eval("EMPNAME") %>' runat="server"></asp:Label>--%>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderStyle-Width="50%" HeaderText="Contract Name">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblContractName" runat="server" Text='<%#Eval("f_ContractNm") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </asp:Panel>
                                    </td>
                                </tr>
                            </caption>
                        </caption>
                    </caption>
                </table>
            </asp:Panel>
            <asp:Button ID="Button2" runat="server" Style="display: none" />
            <ACKT:ModalPopupExtender ID="ModalPopupExtender2" runat="server" TargetControlID="Button2"
                BehaviorID="P1" PopupControlID="pnlContractdtls" CancelControlID="btnExists"
                BackgroundCssClass="modalBackground">
            </ACKT:ModalPopupExtender>
            <asp:Panel ID="pnlContractdtls" runat="server" CssClass="POPopup" ScrollBars="Both"
                Height="550px" Width="500px">
                <div>
                    <table>
                        <tr>
                            <td align="left">
                                <asp:ImageButton ID="btnExists" ImageUrl="~/Images/close.jpg" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <iframe id="IframeContractdtls" runat="server" width="950px" height="550px" frameborder="1">
                                </iframe>
                            </td>
                        </tr>
                    </table>
                </div>
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
