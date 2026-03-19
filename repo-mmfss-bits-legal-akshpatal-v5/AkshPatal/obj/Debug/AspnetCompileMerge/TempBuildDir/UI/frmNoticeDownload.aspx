<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/LegalEmpolyee.Master"
    AutoEventWireup="true" CodeBehind="frmNoticeDownload.aspx.cs" Inherits="AkshPatal.UI.frmNoticeDownload" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <asp:Panel ID="pSearch" Font-Bold="true" GroupingText="Search Notice For Download"
        Width="60%" runat="server" CssClass="Label">
        <table border="0" style="font-weight: normal" cellpadding="2" cellspacing="2" class="Text">
            <tr>
                <td align="left">
                    <asp:Label ID="Label2" runat="server" Text="Notice Period" CssClass="Label"></asp:Label>
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:DropDownList ID="ddlPeriod" runat="server" CssClass="Label" Width="200px" AutoPostBack="True"
                        OnSelectedIndexChanged="ddlPeriod_SelectedIndexChanged1">
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td align="left">
                    <asp:Label ID="Label1" runat="server" Text="Notice Type" CssClass="Label"></asp:Label>
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:DropDownList ID="ddlnotice_name" runat="server" CssClass="Label" Width="200px"
                        AutoPostBack="True" OnSelectedIndexChanged="ddlnotice_name_SelectedIndexChanged">
                        <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                        <asp:ListItem Text="Reminder Notice" Value="R"></asp:ListItem>
                        <asp:ListItem Text="Demand Notice" Value="D"></asp:ListItem>
                        <asp:ListItem Text="Recall Notice" Value="C"></asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td align="left">
                    <asp:Label ID="lblregion" runat="server" Text="Region" CssClass="Label"></asp:Label>
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:DropDownList ID="ddlRegion" runat="server" CssClass="Label" Width="200px" AutoPostBack="True"
                        OnSelectedIndexChanged="ddlRegion_SelectedIndexChanged">
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td align="left">
                    <asp:Label ID="lblBranch" runat="server" Text="Branch" CssClass="Label"></asp:Label>
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:DropDownList ID="ddlBranch" runat="server" CssClass="Label" Width="200px" AutoPostBack="True"
                        OnSelectedIndexChanged="ddlBranch_SelectedIndexChanged">
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td align="left" colspan="3">
                </td>
            </tr>
        </table>
        <table border="0" style="width: 900px; font-weight: normal" cellpadding="2" cellspacing="2"
            class="Text">
            <tr>
                <td>
                    &nbsp;&nbsp;&nbsp;&nbsp;
                </td>
            </tr>
            <tr>
                <td align="left">
                    <asp:Button ID="Btndownload" runat="server" Text="Download All" Visible="false" CssClass="Button"
                        OnClick="Btndownload_Click" />
                </td>
            </tr>
            <tr>
                <td align="left" colspan="3">
                    <asp:GridView ID="gvFile" Font-Names="verdana" AutoGenerateColumns="false" Font-Size="7pt"
                        Height="100%" Width="400px" runat="server">
                        <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878 "></HeaderStyle>
                        <Columns>
                            <asp:TemplateField HeaderStyle-Width="19%" Visible="false" HeaderText="Region Code">
                                <ItemTemplate>
                                    <asp:Label ID="lblRegion" runat="server" Text='<%#Eval("REGION") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-Width="19%" HeaderText="Region Name" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblRegnCode" runat="server" Text='<%#Eval("RGNDES") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-Width="19%" HeaderText="Branch Code">
                                <ItemTemplate>
                                    <asp:Label ID="lblBranch" runat="server" Text='<%#Eval("BRANCH") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-Width="19%" HeaderText="Branch Name">
                                <ItemTemplate>
                                    <asp:Label ID="lblBranchName" runat="server" Text='<%#Eval("BranchName") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-Width="19%" HeaderText="Region Desc">
                                <ItemTemplate>
                                    <asp:Label ID="lblRegionDesc" runat="server" Text='<%#Eval("RegionDesc") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-Width="19%" HeaderText="State Desc">
                                <ItemTemplate>
                                    <asp:Label ID="lblStateDesc" runat="server" Text='<%#Eval("StateDesc") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-Width="19%" HeaderText="FolderName" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblfolderName" runat="server" Text='<%#Eval("FolderName") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-Width="19%" HeaderText="Branch Code" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblpath" runat="server" Text='<%#Eval("path") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField Visible="true" HeaderText="Download">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkDownload" OnClick="lnkDownload_Click " runat="server" Text="Download"></asp:LinkButton>
                                </ItemTemplate>
                                <HeaderStyle Width="3%" />
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </td>
            </tr>
        </table>
    </asp:Panel>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
