<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/LegalMaster2.Master"
    AutoEventWireup="true" CodeBehind="LegalPortfolioEntry.aspx.cs" Inherits="AkshPatal.UI.LegalPortfolioEntry" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="../CSS/StyleSheet.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        .style2
        {
            width: 4%;
        }
        .style3
        {
            width: 1%;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <asp:UpdatePanel ID="updateData" runat="server">
        <ContentTemplate>
            <%-- <asp:Panel ID="pSearch" Font-Bold="true" GroupingText="Search Criteria" CssClass="Label"
                runat="server">--%>
            <table class="Label" width="100%">
                <tr>
                    <td colspan="6">
                    </td>
                </tr>
                <tr>
                    <td class="style2">
                        Contract No <span style="color: Red;">*</span>
                    </td>
                    <td class="style3">
                        :
                    </td>
                    <td width="15%">
                        <asp:TextBox ID="txtContractNo" runat="server" CssClass="Text"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="style2">
                        Visited
                    </td>
                    <td class="style3">
                        :
                    </td>
                    <td width="15%">
                        <asp:DropDownList ID="ddlVisited" runat="server" CssClass="DropWondStyle">
                            <%-- <asp:ListItem Text="Select" Value="0"></asp:ListItem>--%>
                            <asp:ListItem Text="YES" Value="YES"></asp:ListItem>
                            <asp:ListItem Text="NO" Value="NO"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td class="style2">
                        Vehicle Available
                    </td>
                    <td class="style3">
                        :
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlVehicleAvailable" CssClass="DropWondStyle" runat="server">
                            <%-- <asp:ListItem Text="Select" Value="0"></asp:ListItem>--%>
                            <asp:ListItem Text="YES" Value="YES"></asp:ListItem>
                            <asp:ListItem Text="NO" Value="NO"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td class="style2">
                        Borrower Available on the same
                    </td>
                    <td class="style3">
                        :
                    </td>
                    <td width="15%">
                        <asp:DropDownList ID="ddlBorrowerAvailable" runat="server" CssClass="DropWondStyle">
                            <%-- <asp:ListItem Text="Select" Value="0"></asp:ListItem>--%>
                            <asp:ListItem Text="YES" Value="YES"></asp:ListItem>
                            <asp:ListItem Text="NO" Value="NO"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr style="display: none;">
                    <td class="style2">
                        If Address changed
                    </td>
                    <td class="style3">
                        :
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlAddress" CssClass="DropWondStyle" runat="server" Width="200px"
                            AutoPostBack="true" OnSelectedIndexChanged="ddlAddress_SelectedIndexChanged">
                            <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                            <asp:ListItem Text="New Address Of Borrower" Value="Borrower"></asp:ListItem>
                            <asp:ListItem Text="New Address Of Guarantor" Value="Guarantor"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <%--<tr runat="server" visible="false" id="TRBorrowerAddress">--%>
                    <td class="style2">
                        New Address Of Borrower
                    </td>
                    <td class="style3">
                        :
                    </td>
                    <td>
                        <asp:TextBox ID="txtBorrowerAddress" Width="300px" Height="30px" MaxLength="500"
                            runat="server" CssClass="Text" Style="resize: none" TextMode="MultiLine"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="style2">
                        New Address Of Guarantor
                    </td>
                    <td class="style3">
                        :
                    </td>
                    <td>
                        <asp:TextBox ID="txtGuarantorAddress" runat="server" Width="300px" Height="30px"
                            MaxLength="500" CssClass="Text" Style="resize: none" TextMode="MultiLine"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="style2">
                        Potential
                    </td>
                    <td class="style3">
                        :
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlPotential" CssClass="DropWondStyle" runat="server">
                            <%--  <asp:ListItem Text="Select" Value="0"></asp:ListItem>--%>
                            <asp:ListItem Text="YES" Value="YES"></asp:ListItem>
                            <asp:ListItem Text="NO" Value="NO"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td class="style2">
                        Immovable Property
                    </td>
                    <td class="style3">
                        :
                    </td>
                    <td width="15%">
                        <asp:DropDownList ID="ddlImmovableProperty" runat="server" CssClass="DropWondStyle">
                            <%--  <asp:ListItem Text="Select" Value="0"></asp:ListItem>--%>
                            <asp:ListItem Text="YES" Value="YES"></asp:ListItem>
                            <asp:ListItem Text="NO" Value="NO"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td class="style2">
                        Gender
                    </td>
                    <td class="style3">
                        :
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlGender" CssClass="DropWondStyle" runat="server">
                            <%--<asp:ListItem Text="Select" Value="0"></asp:ListItem>--%>
                            <asp:ListItem Text="MALE" Value="MALE"></asp:ListItem>
                            <asp:ListItem Text="FEMALE" Value="FEMALE"></asp:ListItem>
                            <asp:ListItem Text="OTHERS" Value="OTHERS"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td class="style2">
                        Source Of Income <span style="color: Red;">*</span>
                    </td>
                    <td class="style3">
                        :
                    </td>
                    <td width="15%">
                        <asp:DropDownList ID="ddlSourceOfIncome" runat="server" CssClass="DropWondStyle">
                            <%-- <asp:ListItem Text="SELECT" Value="0"></asp:ListItem>
                            <asp:ListItem Text="SALARIED" Value="SALARIED"></asp:ListItem>
                            <asp:ListItem Text="AGRICULTURE" Value="AGRICULTURE"></asp:ListItem>
                            <asp:ListItem Text="BUISSNESS" Value="BUISSNESS"></asp:ListItem>
                            <asp:ListItem Text="PROFESSIONAL" Value="PROFESSIONAL"></asp:ListItem>
                            <asp:ListItem Text="HOLDING PUBLIC OFFICE" Value="HOLDINGPUBLICOFFICE"></asp:ListItem>
                            <asp:ListItem Text="GOV/PVT" Value="GOV/PVT"></asp:ListItem>--%>
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td class="style2">
                        Award Passed
                    </td>
                    <td class="style3">
                        :
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlAwardPassed" CssClass="DropWondStyle" runat="server">
                            <%-- <asp:ListItem Text="Select" Value="0"></asp:ListItem>--%>
                            <asp:ListItem Text="YES" Value="YES"></asp:ListItem>
                            <asp:ListItem Text="NO" Value="NO"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr style="display: none;">
                    <td align="left" colspan="5">
                        <asp:Button ID="btnSave" Text="Save" runat="server" CssClass="Button" OnClick="btnSave_Click" />
                    </td>
                </tr>
            </table>
            <%-- </asp:Panel>--%>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
