<%@ Control Language="C#" AutoEventWireup="true"
    Inherits="UserControl_DynamicDropdownFilter" Codebehind="DynamicDropdownFilter.ascx.cs" %>
<style type="text/css">
    .td_Title
    {
        width: 50px;
    }
</style>
<table>
    <tr>
        <td class="td_Title">
            Zone 
        </td>
        <td>:</td>
        <td>
            <asp:DropDownList ID="ddlZone" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlZone_SelectedIndexChanged"
                Width="150px">
            </asp:DropDownList>
        </td>
    </tr>
    <tr>
        <td class="td_Title">
            State 
        </td>
         <td>:</td>
        <td>
            <asp:DropDownList ID="ddlState" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlState_SelectedIndexChanged"
                Width="150px">
            </asp:DropDownList>
        </td>
    </tr>
    <tr>
        <td class="td_Title">
            Region 
        </td>
         <td>:</td>
        <td>
            <asp:DropDownList ID="ddlRegion" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlRegion_SelectedIndexChanged"
                Width="150px">
            </asp:DropDownList>
        </td>
    </tr>
    <tr>
        <td class="td_Title">
            Branch 
        </td>
         <td>:</td>
        <td>
            <asp:DropDownList ID="ddlBranch" runat="server" Width="150px">
            </asp:DropDownList>
        </td>
    </tr>
</table>
