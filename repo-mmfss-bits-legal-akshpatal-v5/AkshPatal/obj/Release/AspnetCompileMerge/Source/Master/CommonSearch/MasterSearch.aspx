<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/AkshPatal.Master" AutoEventWireup="true" CodeBehind="MasterSearch.aspx.cs" Inherits="AkshPatal.Master.CommonSearch.MasterSearch" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<table width="100%">
    <tr>
        <td>       
                   
            <fieldset style="width:500px">
            <legend class="LegandText">Search Criteria</legend>
            <table>
                <tr>
                    <td class="td_Subtitle" align="left" valign="top">
                        Select Search Type
                    </td>
                    <td class="td_Subtitle" align="left" valign="top">
                        :
                    </td>
                    <td align="left">
                        <asp:DropDownList ID="ddlSearch" CssClass="DropWondStyle" runat="server">
                            <asp:ListItem Value="0">------Select------</asp:ListItem>
                            <asp:ListItem Value="1">Code</asp:ListItem>
                            <asp:ListItem Value="2">Name</asp:ListItem>
                        </asp:DropDownList>            
                    </td>
                     <td align="left">
                      &nbsp&nbsp&nbsp  <asp:TextBox ID="txtSearch" CssClass="Text" runat="server"></asp:TextBox>
                     </td>                   
                </tr>
                
            </table>
            </fieldset>
       </td> 
        
    </tr>
    
    <tr>
        <td>
        <br />
            <asp:Label ID="Label2" runat="server" CssClass="td_Subtitle" 
                ForeColor="Red" Text="This Is Top 10 Records. " Visible="False"></asp:Label>
        <br />
            <asp:GridView ID="gvData" CssClass="GridStyle" onrowcommand="gvData_RowCommand"  Width="100%" AutoGenerateColumns="true" runat="server">
            <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878 "></HeaderStyle>
                    <Columns>
                        <asp:TemplateField  AccessibleHeaderText="Edit">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkBtn" runat="server" CommandArgument='<%# Eval("SEQCODE") %>'
                                    Text="Edit">                                        
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
            </asp:GridView>
        </td>
    </tr>  
   
</table>
</asp:Content>
