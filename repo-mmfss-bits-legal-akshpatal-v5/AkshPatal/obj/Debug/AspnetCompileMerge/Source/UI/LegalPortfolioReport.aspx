<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="LegalPortfolioReport.aspx.cs"
    Inherits="AkshPatal.UI.LegalPortfolioReport" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="../CSS/StyleSheet.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <table class="Text" width="100%">
            <tr style="display: none;">
                <td colspan="6" align="right">
                    <asp:Button ID="btnback" runat="server" Text="Back" CssClass="Button" OnClick="btnback_Click" />
                </td>
            </tr>
            <tr>
                <td style="width: 20%;">
                    <asp:Label ID="Label1" runat="server" Text="Contract No " CssClass="Label"></asp:Label>
                </td>
                <td align="left" style="width: 50%;">
                    <asp:Label ID="lblContractNo" runat="server" Text="" CssClass="Label" Font-Bold="true"></asp:Label>
                </td>
            </tr>
            <tr>
                <td style="width: 20%;">
                    <asp:Label ID="Label2" runat="server" Text="Name " CssClass="Label"></asp:Label>
                </td>
                <td align="left" style="width: 50%;">
                    <asp:Label ID="lblContractName" runat="server" Text="" CssClass="Label" Font-Bold="true"></asp:Label>
                </td>
            </tr>
            <tr runat="server" id="TRLitigated" visible="false">
                <td style="width: 20%;">
                    <asp:Label ID="Label3" runat="server" Text="Litigated " CssClass="Label"></asp:Label>
                </td>
                <td align="left" style="width: 30%;">
                    <asp:Label ID="lblLitigated" runat="server" Text="" CssClass="Label" Font-Bold="true"></asp:Label>
                </td>
            </tr>
            <tr runat="server" id="TRAgeAllocation" visible="false">
                <td style="width: 20%;">
                    <asp:Label ID="Label5" runat="server" Text="Age Allocation " CssClass="Label"></asp:Label>
                </td>
                <td align="left" style="width: 30%;">
                    <asp:Label ID="lblAgeAllocation" runat="server" Text="" CssClass="Label" Font-Bold="true"></asp:Label>
                </td>
            </tr>
            <tr runat="server" id="TRNatureOfContract_ALL" visible="false">
                <td style="width: 20%;">
                    <asp:Label ID="Label7" runat="server" Text="Nature Of Contract As On Date Allocation "
                        CssClass="Label"></asp:Label>
                </td>
                <td align="left" style="width: 50%;">
                    <asp:Label ID="lblNatureOfContractAsOnDate_All" runat="server" Text="" CssClass="Label"
                        Font-Bold="true"></asp:Label>
                </td>
            </tr>
            <tr runat="server" id="TRNatureOfContract" visible="false">
                <td style="width: 20%;">
                    <asp:Label ID="Label9" runat="server" Text="Nature Of Contract As On Date " CssClass="Label"></asp:Label>
                </td>
                <td align="left" style="width: 50%;">
                    <asp:Label ID="lblNatureOfContractAsOnDate" runat="server" Text="" CssClass="Label"
                        Font-Bold="true"></asp:Label>
                </td>
            </tr>
            <tr runat="server" id="TRCurrentAge" visible="false">
                <td style="width: 20%;">
                    <asp:Label ID="Label11" runat="server" Text="Current Age As OnDate " CssClass="Label"></asp:Label>
                </td>
                <td align="left" style="width: 50%;">
                    <asp:Label ID="lblCurrentAgeAsOnDate" runat="server" Text="" CssClass="Label" Font-Bold="true"></asp:Label>
                </td>
            </tr>
            <tr runat="server" id="TRTotalReceivableAsonDate" visible="false">
                <td style="width: 20%;">
                    <asp:Label ID="Label4" runat="server" Text="Total Receivable As On Date " CssClass="Label"></asp:Label>
                </td>
                <td align="left" style="width: 50%;">
                    <asp:LinkButton ID="lnkTotalReceivableAsonDate" runat="server"></asp:LinkButton>
                    <%-- <asp:Label ID="Label6" runat="server" Text="" CssClass="Label" Font-Bold="true"></asp:Label>--%>
                </td>
            </tr>
            <tr valign="top">
                <td colspan="4">
                    <asp:Label ID="lblMessage" runat="server" Text="" CssClass="Label" Visible="false"
                        Font-Bold="true"></asp:Label>
                    <br />
                    <asp:GridView Width="100%" Font-Bold="false" CssClass="GridStyle" AllowPaging="false"
                        PagerStyle-VerticalAlign="Middle" runat="server" AutoGenerateColumns="False"
                        ID="gvPortfolioRpt" Font-Names="verdana" Font-Size="7pt" Visible="false">
                        <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878 "></HeaderStyle>
                        <Columns>
                            <asp:BoundField DataField="Visited" HeaderText="Visited" />
                            <asp:BoundField DataField="VehicleAvailable" HeaderText="VehicleAvailable" />
                            <asp:BoundField DataField="BorrowerAvailable" HeaderText="Borrower Available" />
                            <asp:BoundField DataField="BorrowerAddress" HeaderText="Borrower Address" />
                            <asp:BoundField DataField="GuarantorAddress" HeaderText="Guarantor Address" />
                            <asp:BoundField DataField="Potential" HeaderText="Potential" />
                            <asp:BoundField DataField="ImmovableProperty" HeaderText="Immovable Property" />
                            <asp:BoundField DataField="Gender" HeaderText="Gender" />
                            <asp:BoundField DataField="SourceOfIncome" HeaderText="Source Of Income" />
                            <asp:BoundField DataField="AwardPassed" HeaderText="Award Passed" />
                            <%--<asp:BoundField DataField="Litigated" HeaderText="Litigated" />
                            <asp:BoundField DataField="AgeAllocation" HeaderText="Age Allocation" />
                            <asp:BoundField DataField="NatureOfContractAsOnDate" HeaderText="Nature Of Contract As On Date Allocation" />
                            <asp:BoundField DataField="CurrentAgeAsOnDate" HeaderText="Current Age As OnDate" />
                            <asp:BoundField DataField="NatureOfContractAsOnDate" HeaderText="Nature Of Contract As On Date" />--%>
                        </Columns>
                    </asp:GridView>
                </td>
            </tr>
            <%--   <tr>
                <td style="width: 110px;">
                    <asp:Label ID="Label2" Text="Visited" CssClass="Label" runat="server"></asp:Label>
                </td>
                <td style="width: 11px;">
                    :
                </td>
                <td>
                    <asp:Label ID="lblVisited" CssClass="Label" runat="server"></asp:Label>
                </td>
                <td style="width: 110px;">
                    <asp:Label ID="Label1" Text="Vehicle Available" CssClass="Label" runat="server"></asp:Label>
                </td>
                <td style="width: 11px;">
                    :
                </td>
                <td>
                    <asp:Label ID="lblVehicleAvailable" CssClass="Label" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td style="width: 110px;">
                    <asp:Label ID="Label4" Text="Borrower Available on the same" CssClass="Label" runat="server"></asp:Label>
                </td>
                <td style="width: 11px;">
                    :
                </td>
                <td>
                    <asp:Label ID="lblBorrowerAvailable" CssClass="Label" runat="server"></asp:Label>
                </td>
                <%--<td style="width: 110px;">
                    If address changed
                </td>
                <td style="width: 11px;">
                    :
                </td>
                <td>
                    <asp:Label ID="lbladdresschanged" Text="N/A" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td style="width: 110px;">
                    <asp:Label ID="Label5" Text="New Address Of Borrower" CssClass="Label" runat="server"></asp:Label>
                </td>
                <td style="width: 11px;">
                    :
                </td>
                <td>
                    <asp:Label ID="lblBorrowerAddress" CssClass="Label" runat="server"></asp:Label>
                    &nbsp;
                </td>
                <td style="width: 110px;">
                    <asp:Label ID="Label6" Text="New Address Of Guarantor" CssClass="Label" runat="server"></asp:Label>
                </td>
                <td style="width: 11px;">
                    :
                </td>
                <td>
                    <asp:Label ID="lblGuarantorAddress" CssClass="Label" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td style="width: 110px;">
                    <asp:Label ID="Label7" Text="Potential" CssClass="Label" runat="server"></asp:Label>
                </td>
                <td style="width: 11px;">
                    :
                </td>
                <td>
                    <asp:Label ID="lblPotential" CssClass="Label" runat="server"></asp:Label>
                    &nbsp;
                </td>
                <td style="width: 110px;">
                    <asp:Label ID="Label8" Text="Immovable property" CssClass="Label" runat="server"></asp:Label>
                </td>
                <td style="width: 11px;">
                    :
                </td>
                <td>
                    <asp:Label ID="lblImmovableproperty" CssClass="Label" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td style="width: 110px;">
                    <asp:Label ID="Label9" Text="Gender" CssClass="Label" runat="server"></asp:Label>
                </td>
                <td style="width: 11px;">
                    :
                </td>
                <td>
                    <asp:Label ID="lblGender" CssClass="Label" runat="server"></asp:Label>
                </td>
                <td style="width: 110px;">
                    <asp:Label ID="Label10" Text="Source of income" CssClass="Label" runat="server"></asp:Label>
                </td>
                <td style="width: 11px;">
                    :
                </td>
                <td>
                    <asp:Label ID="lblSourceofincome" CssClass="Label" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td style="width: 110px;">
                    <asp:Label ID="Label11" Text="Settled" CssClass="Label" runat="server"></asp:Label>
                </td>
                <td style="width: 11px;">
                    :
                </td>
                <td>
                    <asp:Label ID="lblSettled" CssClass="Label" runat="server"></asp:Label>
                </td>
                <td style="width: 110px;">
                    <asp:Label ID="Label12" Text="Litigated" CssClass="Label" runat="server"></asp:Label>
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:Label ID="lblLitigated" CssClass="Label" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td style="width: 110px;">
                    <asp:Label ID="Label3" Text="Award Passed" CssClass="Label" runat="server"></asp:Label>
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:Label ID="lblAwardPassed" CssClass="Label" runat="server"></asp:Label>
                </td>
                <td style="width: 110px;">
                    <asp:Label ID="Label13" Text="EP filed" CssClass="Label" runat="server"></asp:Label>
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:Label ID="lblled" CssClass="Label" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td style="width: 110px;">
                    <asp:Label ID="Label14" CssClass="Label" Text="Age as on date of Allocation" runat="server"></asp:Label>
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:Label ID="lblAgeasondateofAllocation" CssClass="Label" runat="server"></asp:Label>
                </td>
                <td style="width: 110px;">
                    <asp:Label ID="Label15" CssClass="Label" Text="Nature of contract as on date of Allocation"
                        runat="server"></asp:Label>
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:Label ID="lblNatureofcontractAll" CssClass="Label" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td style="width: 110px;">
                    <asp:Label ID="Label16" CssClass="Label" Text="Receivable as on date of Allocation"
                        runat="server"></asp:Label>
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:Label ID="lblReceivabledateofAllocation" CssClass="Label" runat="server"></asp:Label>
                </td>
                <td style="width: 110px;">
                    <asp:Label ID="Label18" Text="Current age as on date" CssClass="Label" runat="server"></asp:Label>
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:Label ID="lblCurrentageasondate" CssClass="Label" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td style="width: 110px;">
                    <asp:Label ID="Label19" CssClass="Label" Text="Nature of contract as on date" runat="server"></asp:Label>
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:Label ID="lblNatureofcontractasondate" CssClass="Label" runat="server"></asp:Label>
                </td>
                <td style="width: 110px;">
                    <asp:Label ID="Label20" Text="Total receivable as on date" CssClass="Label" runat="server"></asp:Label>
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:Label ID="Label17" CssClass="Label" runat="server"></asp:Label>
                </td>
            </tr>--%>
        </table>
    </div>
    </form>
</body>
</html>
