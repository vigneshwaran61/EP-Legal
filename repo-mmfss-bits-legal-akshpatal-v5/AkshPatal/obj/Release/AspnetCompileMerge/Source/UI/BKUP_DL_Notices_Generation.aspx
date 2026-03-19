<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/AkshPatal.Master" AutoEventWireup="true"
    CodeBehind="BKUP_DL_Notices_Generation.aspx.cs" Inherits="AkshPatal.UI.BKUP_DL_Notices_Generation" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<img src="../Images/MahindraLogo.png" />
    <div id="divContent" runat="server">
    </div>
    <asp:Image runat="server" ImageUrl="~/Images/MahindraLogo.png"/>
    <asp:Button ID="btn_process" runat="server" CssClass="" Text="Process" OnClick="btn_process_Click" />
    <asp:GridView Width="100%" Height="100%" ID="gv_DLNotice" AutoGenerateColumns="False"
        runat="server" Font-Names="verdana" Font-Size="7pt" EmptyDataText="No Record Found">
        <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878 "></HeaderStyle>
        <Columns>
            <asp:TemplateField HeaderText="">
                <HeaderTemplate>
                    <asp:CheckBox ID="gvchkbx_AllGenerated" runat="server" AutoPostBack="true" OnCheckedChanged="gvchkbx_AllGenerated_CheckedChanged" />
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:CheckBox ID="gvchkbx_Generated" runat="server" />
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Doc Link ID" Visible="false">
                <ItemTemplate>
                    <asp:Label runat="server" ID="gvlbl_conno" Text='<%# Eval("NEW_HPANO") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="NEW_HPANO" HeaderText="Contract No." />
            <asp:BoundField DataField="HPA_DATE" HeaderText="Date" />
            <asp:BoundField DataField="ASSDES" HeaderText="Asset Description" />
            <asp:BoundField DataField="EMI" HeaderText="EMI" />
            <asp:BoundField DataField="loss_booked" HeaderText="Loss Booked" />
            <asp:BoundField DataField="NAME" HeaderText="Borrower" />
            <%--<asp:BoundField DataField="ADDRESS" HeaderText="Address" />--%>
            <asp:BoundField DataField="gu_Name" HeaderText="Guaranter" />
            <%--<asp:BoundField DataField="GU_ADDRESS" HeaderText="Gu-Address" />--%>
            <asp:BoundField DataField="CO_NAME" HeaderText="Co-Borrower" />
            <%--<asp:BoundField DataField="CO_ADDRESS" HeaderText="Co-Address" />--%>
            <asp:BoundField DataField="BRANCH" HeaderText="Branch" />
            <asp:BoundField DataField="STATE_DES" HeaderText="State" />         
            
            <asp:BoundField DataField="PLACE" HeaderText="Place" />
            <asp:BoundField DataField="postoffice" HeaderText="PostOffice" />
            <asp:BoundField DataField="ROAD_NAME" HeaderText="Road Name" />
            <asp:BoundField DataField="LANDMARK" HeaderText="Landmark" />
            <asp:BoundField DataField="CITY_VILLAGE" HeaderText="City Village" />
            <asp:BoundField DataField="STATE_CODE" HeaderText="State Code" />
            <asp:BoundField DataField="DISTRICT_CODE" HeaderText="District Code" />
            <asp:BoundField DataField="TALUK" HeaderText="Taluka" />
            <asp:BoundField DataField="PIN_CODE" HeaderText="Pin Code" />

            <asp:BoundField DataField="CO_PLACE" HeaderText="Co-Place" />
            <asp:BoundField DataField="CO_postoffice" HeaderText="Co-PostOffice" />
            <asp:BoundField DataField="CO_ROAD_NAME" HeaderText="Co-Road Name" />
            <asp:BoundField DataField="CO_ANDMARK" HeaderText="Co-Landmark" />
            <asp:BoundField DataField="CO_CITY_VILLAGE" HeaderText="Co-City Village" />
            <asp:BoundField DataField="CO_STATE_CODE" HeaderText="Co-State Code" />
            <asp:BoundField DataField="CO_DISTRICT_CODE" HeaderText="Co-District Code" />
            <asp:BoundField DataField="CO_TALUK" HeaderText="Co-Taluka" />
            <asp:BoundField DataField="CO_PIN_CODE" HeaderText="Co-Pin Code" />         								

            <asp:BoundField DataField="gu_PLACE" HeaderText="Gu-Place" />
            <asp:BoundField DataField="gu_postoffice" HeaderText="Gu-PostOffice" />
            <asp:BoundField DataField="gu_ROAD_NAME" HeaderText="Gu-Road Name" />
            <asp:BoundField DataField="gu_LANDMARK" HeaderText="Gu-Landmark" />
            <asp:BoundField DataField="gu_CITY_VILLAGE" HeaderText="Gu-City Village" />
            <asp:BoundField DataField="gu_STATE_CODE" HeaderText="Gu-State Code" />
            <asp:BoundField DataField="gu_DISTRICT_CODE" HeaderText="Gu-District Code" />
            <asp:BoundField DataField="gu_TALUK" HeaderText="Gu-Taluka" />
            <asp:BoundField DataField="gu_pincode" HeaderText="Gu-Pin Code" />
                                 
        </Columns>
    </asp:GridView>
</asp:Content>
