<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/AkshPatal.Master" AutoEventWireup="true"
    CodeBehind="CourtBranchMapping.aspx.cs" Inherits="AkshPatal.Master.Legal.CourtBranchMapping" %>

<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="Server">
    <style type="text/css">
        .SumoSelect {
            width: 100%;
        }

        .gridview {
            background-color: #fff;
            padding: 2px;
            margin: 2% auto;
        }

            .gridview a {
                margin: auto 1%;
                background-color: #c1c1c1;
                padding: 1px 3px 1px 3px;
                color: #fff;
                color: #fff;
                text-decoration: none;
                -o-box-shadow: 1px 1px 1px #111;
                -moz-box-shadow: 1px 1px 1px #111;
                -webkit-box-shadow: 1px 1px 1px #111;
                box-shadow: 1px 1px 1px #111;
            }

            .gridview span {
                background-color: #ae2676;
                padding: 1px 3px 1px 3px;
                color: #fff;
                -o-box-shadow: 1px 1px 1px #111;
                -moz-box-shadow: 1px 1px 1px #111;
                -webkit-box-shadow: 1px 1px 1px #111;
                box-shadow: 1px 1px 1px #111;
            }

        label {
            font-size: small;
        }
    </style>
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>

            <div>
                <table width="100%">
                    <tr valign="top" class="td_Subtitle">

                        <td class="td_Subtitle">
                            <asp:Label ID="lblNP" runat="server" Text=" Nature Proceeding"></asp:Label>
                        </td>
                        <td>:
                        </td>
                        <td>
                            <asp:DropDownList ID="ddlNatureProceeding" CssClass="DropWondStyleMast" runat="server"
                                AppendDataBoundItems="true" OnSelectedIndexChanged="ddlNatureProceeding_SelectedIndexChanged"
                                AutoPostBack="True" TabIndex="3">
                                <asp:ListItem Value="0" Selected="True" Text="Please Select"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td class="td_Subtitle">
                            <asp:Label ID="lblCaseDesc" runat="server" Text="Case Description"></asp:Label>
                        </td>
                        <td>:
                        </td>
                        <td>
                            <asp:DropDownList ID="ddlCaseDescription" CssClass="DropWondStyleMast" runat="server"
                                AppendDataBoundItems="true" OnSelectedIndexChanged="ddlCaseDescription_SelectedIndexChanged"
                                AutoPostBack="True" TabIndex="3">
                                <asp:ListItem Value="0" Selected="True" Text="Please Select"></asp:ListItem>
                            </asp:DropDownList>
                        </td>

                    </tr>
                    <tr valign="top" class="td_Subtitle">
                        <td class="td_Subtitle">
                            <asp:Label ID="lblCourtType" runat="server" Text="Court Type"></asp:Label>
                        </td>
                        <td>:
                        </td>
                        <td>
                            <asp:DropDownList ID="ddlCourtType" CssClass="DropWondStyleMast" runat="server" AppendDataBoundItems="true"
                                TabIndex="3" OnSelectedIndexChanged="ddlCourtType_SelectedIndexChanged" AutoPostBack="True">
                                <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr valign="top" class="td_Subtitle">
                        <td class="td_Subtitle">
                            <asp:Label ID="lblCourtname" runat="server" Text="Court Name"></asp:Label>
                        </td>
                        <td>:
                        </td>
                        <td>
                            <asp:DropDownList ID="ddlCourtName" CssClass="DropWondStyleMast" runat="server" AppendDataBoundItems="true"
                                TabIndex="3" OnSelectedIndexChanged="ddlCourtName_SelectedIndexChanged" AutoPostBack="True">
                                <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                            </asp:DropDownList>
                        </td>

                    </tr>
                    <tr>
                        <td class="td_Subtitle">
                            <asp:Label ID="lblState" runat="server" Text="State"></asp:Label>
                        </td>
                        <td>:
                        </td>
                        <td>
                            <asp:DropDownList ID="ddlState" CssClass="DropWondStyleMast" runat="server"
                                AppendDataBoundItems="true" OnSelectedIndexChanged="ddlState_SelectedIndexChanged"
                                AutoPostBack="True" TabIndex="3">
                                <asp:ListItem Value="0" Selected="True" Text="Please Select"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                    
                </table>
                <br />
                <br />
                <br />
                <table width="100%" id="tblmapunmap" runat="server" visible="false">
                    <tr>
                        <td class="td_Subtitle" style="width: 40%;"> 
                            <div style="height: 100px;">

                            <%--<div class="table-responsive" style="max-height: 400px; overflow: auto; text-align: center;">--%>
                                <asp:GridView runat="server" 
                                    ID="gvUnMappedBranch" AutoGenerateColumns="false" DataKeyNames="BRANCH" CssClass="table table-default" Width="70%">
                                    <Columns>
                                        <asp:TemplateField AccessibleHeaderText="Edit">
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="chkboxSelectAll" AutoPostBack="true" runat="server" OnCheckedChanged="chkboxSelectAllUnMapped_CheckedChanged" />
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox runat="server" ID="chkSelect" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="BRNDES" HeaderText="Branch Description" />
                                    </Columns>
                                </asp:GridView>
                                </div>
                          <%--  </div>--%>
                        </td>
                        <td style="width: 20%;"> 
                              <div class="col-md-2 text-center" style="padding-top: 10px;">
                                <asp:Button ID="btnLeft" runat="server" CssClass="btn btn-gray" Text=" &gt;&gt; "
                                    OnClick="btnLeft_Click"
                                    ToolTip="Click To Add Data" />
                                <br />
                                <br />
                                <asp:Button ID="btnRight" runat="server"
                                    CssClass="btn btn-gray" Text=" &lt;&lt; " OnClick="btnRight_Click"
                                    ToolTip="Click To Remove Data" />
                            </div>
                        </td>
                        <td class="td_Subtitle" style="width: 40%;">
                            <div style="height: 100px;">
                           <%-- <div class="table-responsive" style="max-height: 400px; overflow: auto; text-align: center;">--%>
                                <asp:GridView  runat="server"
                                    ID="gvMappedBranch" AutoGenerateColumns="false" DataKeyNames="BRANCH" CssClass="table table-default" Width="70%">
                                    <Columns>
                                        <asp:TemplateField AccessibleHeaderText="Edit">
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="chkboxSelectAll" AutoPostBack="true" runat="server" OnCheckedChanged="chkboxSelectAllMapped_CheckedChanged" />
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox runat="server" ID="chkSelect" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="BRNDES" HeaderText="Branch Description" />
                                    </Columns>
                                </asp:GridView>
                                </div>
                           <%-- </div>--%>
                        </td>

                    </tr>
                  
                </table>
            </div>



        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

<%--OnSelectedIndexChanged="ddlCourtType_SelectedIndexChanged"
     
     OnCheckedChanged="chkboxSelectAllMapped_CheckedChanged"
    OnClick="btnLeft_Click"  OnClick="btnRight_Click"
--%>