<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/LegalEmpolyee.Master"
    AutoEventWireup="true" CodeBehind="MonthlyProcess.aspx.cs" Inherits="AkshPatal.UI.MonthlyProcess" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <style type="text/css">
        .processMessage
        {
            position: fixed;
            top: 39%;
            left: 41%;
            padding: 10px;
            width: 20%;
            z-index: 1001;
            order: outset 3px #6389ab;
        }
        
        .progressBackgroundFilter
        {
            position: fixed;
            top: 0px;
            bottom: 0px;
            left: 0px;
            right: 0px;
            overflow: hidden;
            padding: 0;
            margin: 0;
            background-color: #FFFFFF;
            filter: alpha(opacity=60);
            opacity: 0.60;
            z-index: 1000;
        }
        #blocker
        {
            position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            opacity: .5;
            background-color: #000;
            z-index: 1000;
        }
        #blocker div
        {
            position: absolute;
            top: 50%;
            left: 50%;
            width: 5em;
            height: 2em;
            margin: -1em 0 0 -2.5em;
            color: #fff;
            font-weight: bold;
        }
    </style>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:UpdatePanel ID="UpdateProgress2" runat="server">
        <ContentTemplate>
            <asp:Panel ID="uPnlProcess" runat="server">
                <table align="center" width="100%">
                    <tr>
                        <td align="left">
                            <asp:Panel ID="pnlMsg" CssClass="Label" Font-Bold="true" runat="server" GroupingText="Following is sequence of monthly process for the month of november, 2012">
                                <table>
                                    <tr class="Label">
                                        <td class="Label" valign="top">
                                            <div>
                                                1. Usp_Lgl_Bulk_BackupLegalProcess.
                                                <br />
                                                2. Usp_Lgl_Bulk_ProcessTransferRecords 11 ,2012 ,23066642 .
                                                <br />
                                                3. Usp_Lgl_Bulk_Manual_ProcessLegalContracts 11 ,2012 ,23066642 ,AGE .
                                                <br />
                                                4. Usp_Lgl_Bulk_Manual_ProcessLegalContracts 11 ,2012 ,23066642 ,BD .
                                                <br />
                                                5. Usp_Lgl_Bulk_Manual_ProcessLegalContracts 11 ,2012 ,23066642 ,DL .
                                                <br />
                                                6. Usp_Lgl_Bulk_Manual_LegalDataProcess 11 ,November ,2012 ,1 ,AGE>11 .
                                                <br />
                                                7. Usp_Lgl_Bulk_Manual_LegalDataProcess 11 ,November ,2012 ,1 ,BD .
                                                <br />
                                                8. Usp_Lgl_Bulk_Manual_LegalDataProcess 11 ,November ,2012 ,1 ,DL .
                                                <br />
                                                9. Usp_Lgl_Bulk_Process_UnAllocatedContracts 11 ,2012 .
                                                <br />
                                            </div>
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </td>
                    </tr>
                    <tr>
                        <td align="center">
                            <asp:Label ID="lblValidationmsg" ForeColor="Blue" Font-Size="10pt" Font-Bold="true"
                                runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="center">
                            <asp:GridView ID="gvData" Width="100%" AutoGenerateColumns="False" Font-Names="verdana"
                                Font-Size="8pt" runat="server">
                                <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878 "></HeaderStyle>
                                <Columns>
                                    <asp:TemplateField HeaderStyle-HorizontalAlign="Left" HeaderText="SPName">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSPName" runat="server" Text='<%#Eval("SPName") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Left" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderStyle-HorizontalAlign="Center" HeaderText="Month">
                                        <ItemTemplate>
                                            <asp:Label ID="lblMonth" runat="server" Text='<%#Eval("Month") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderStyle-HorizontalAlign="Center" HeaderText="MonthName">
                                        <ItemTemplate>
                                            <asp:Label ID="lblMonthName" runat="server" Text='<%#Eval("MonthName") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderStyle-HorizontalAlign="Center" HeaderText="Year">
                                        <ItemTemplate>
                                            <asp:Label ID="lblYear" runat="server" Text='<%#Eval("Year") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderStyle-HorizontalAlign="Center" HeaderText="UserCode" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblUserCode" runat="server" Text='<%#Eval("UserCode") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderStyle-HorizontalAlign="Center" HeaderText="ID" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblID" runat="server" Text='<%#Eval("ID") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderStyle-HorizontalAlign="Center" HeaderText="Type" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblType" runat="server" Text='<%#Eval("Type") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderStyle-HorizontalAlign="Center" HeaderText="Sequence" Visible="true">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSPID" runat="server" Text='<%#Eval("SPID") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderStyle-HorizontalAlign="Center" HeaderText="Execute">
                                        <ItemTemplate>
                                            <asp:Button ID="btnProcess" OnClick="btnProcess_Click" Visible="false" runat="server"
                                                Text="Process" Font-Names="Verdana" Font-Size="10pt" />
                                            <asp:Label ID="lblProcess" runat="server" Visible="true" Text="Unprocessed" Font-Names="Verdana"
                                                Font-Size="10pt"></asp:Label>
                                            <%--  <cc1:ConfirmButtonExtender ID="btnProcess_ConfirmButtonExtender" runat="server" ConfirmText="Are you sure to process?"
                                                TargetControlID="btnProcess">
                                            </cc1:ConfirmButtonExtender>--%>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </td>
                    </tr>
                    <tr>
                        <td align="left">
                            <asp:Label ID="lblSPDtl" runat="server" CssClass="Label" ForeColor="Blue"></asp:Label><br />
                        </td>
                    </tr>
                    <tr>
                        <td align="left">
                            <asp:Button ID="btnExecute" Visible="false" runat="server" Text="Execute" OnClick="btnExecute_Click" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
    <div id="divProgress">
        <asp:UpdateProgress ID="updateProgress" runat="server" DisplayAfter="250">
            <ProgressTemplate>
                <div id="progressBackgroundFilter" class="progressBackgroundFilter">
                </div>
                <center>
                    <div id="processMessage" class="processMessage">
                        <span style="font-family: Verdana; font-size: small; font-weight: bold">Please Wait</span>
                        <br />
                        <img src="../Images/Process.gif" alt="Loading..." />
                    </div>
                </center>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
</asp:Content>
