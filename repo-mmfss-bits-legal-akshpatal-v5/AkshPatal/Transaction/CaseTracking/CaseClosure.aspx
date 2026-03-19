<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/AkshPatal.Master" AutoEventWireup="true" CodeBehind="CaseClosure.aspx.cs" Inherits="AkshPatal.Transaction.CaseTracking.CaseClosure" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <style type="text/css">
        #ContentPlaceHolder1_tblorder td input,
        #ContentPlaceHolder1_tblorder td textarea,
        #ContentPlaceHolder1_tblorder td select {
            width: 149px;
        }
    </style>
    <script type="text/javascript">
        $(document).ready(function () {
            SearchAlmNameText();
            SearchSlmNameText();
        });

        function SearchAlmNameText() {
            $('#<%=txtAlmName.ClientID %>').autocomplete({
                minLength: 3,
                source: function (request, response) {
                    var objreq = {};
                    objreq.LookupId = '2';
                    objreq.LookupCode = null;
                    objreq.LookupDesc = $('#<%=txtAlmName.ClientID %>').val();
                    var qurl = "CaseRecording.aspx/GetEmployeeName";
                    $.ajax({
                        type: "POST",
                        contentType: "application/json; charset=utf-8",
                        url: "CaseRecording.aspx/GetEmployeeName",
                        data: "{'perfixText':'" + $('#<%=txtAlmName.ClientID %>').val() + "'}",
                        dataType: "json",
                        success: function (result) {
                            var data = result;
                            console.log(data);

                            if (data.d != undefined && data.d != null && data.d.length > 0) {
                                response($.map(data.d, function (item) {

                                    return {
                                        label: item,
                                        value: item,
                                        id: item,
                                        code: item,
                                    }

                                }));
                            } else {

                                response([{ label: 'No Record Found !!', value: '' }]);
                            }
                        },
                        error: function (XMLHttpRequest, textStatus, errorThrown) {
                        }
                    });
                },
                select: function (event, ui) {
                    if (ui.item.value == '' || ui.item.value == 'No Record Found !!') {
                        $(this).val("");
                        return false;
                    } else {
                        $('#<%=txtAlmName.ClientID %>').val(ui.item.label);
                    }
                },
                focus: function (event, ui) {
                    $('#<%=txtAlmName.ClientID %>').val(ui.item.label);
                }
            });
        }

        function SearchSlmNameText() {
            $('#<%=txtSlmName.ClientID %>').autocomplete({
                minLength: 3,
                source: function (request, response) {
                    var objreq = {};
                    objreq.LookupId = '2';
                    objreq.LookupCode = null;
                    objreq.LookupDesc = $('#<%=txtSlmName.ClientID %>').val();
                    var qurl = "CaseRecording.aspx/GetEmployeeName";
                    $.ajax({
                        type: "POST",
                        contentType: "application/json; charset=utf-8",
                        url: "CaseRecording.aspx/GetEmployeeName",
                        data: "{'perfixText':'" + $('#<%=txtSlmName.ClientID %>').val() + "'}",
                        dataType: "json",
                        success: function (result) {
                            var data = result;
                            console.log(data);

                            if (data.d != undefined && data.d != null && data.d.length > 0) {
                                response($.map(data.d, function (item) {

                                    return {
                                        label: item,
                                        value: item,
                                        id: item,
                                        code: item,
                                    }

                                }));
                            } else {

                                response([{ label: 'No Record Found !!', value: '' }]);
                            }
                        },
                        error: function (XMLHttpRequest, textStatus, errorThrown) {
                        }
                    });
                },
                select: function (event, ui) {
                    if (ui.item.value == '' || ui.item.value == 'No Record Found !!') {
                        $(this).val("");
                        return false;
                    } else {
                        $('#<%=txtSlmName.ClientID %>').val(ui.item.label);
                    }
                },
                focus: function (event, ui) {
                    $('#<%=txtSlmName.ClientID %>').val(ui.item.label);
                }
            });
        }

        function UploadFile(fileUpload) {
            if (fileUpload.value != '') {
                document.getElementById("<%=button1.ClientID %>").click();
            }
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <%--<h3>
        ujwala Rahane
    </h3>--%>

    <asp:Panel ID="divNonCriminal" CssClass="Pannel" runat="server"
        GroupingText="Case Details" Visible="false">
        <table id="tblrec" runat="server" width="100%">
            <tr>
                <td valign="top" align="left" class="td_Subtitle">Product 
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left">
                    <asp:TextBox ID="txtProduct" Enabled="false" CssClass="Text" runat="server"></asp:TextBox>
                </td>
                <td valign="top" align="left" class="td_Subtitle">Legal Vertical 
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left">
                    <asp:TextBox ID="txtLegalVertical" Enabled="false" CssClass="Text" runat="server"></asp:TextBox>
                </td>
                <td valign="top" align="left" class="td_Subtitle">AG NO
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left">
                    <asp:TextBox ID="txtAGNO" Enabled="false" CssClass="Text" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" class="td_Subtitle">Nature of Proceedigs
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left">
                    <asp:TextBox ID="txtNatureofProceedigs" Enabled="false" CssClass="Text" runat="server"></asp:TextBox>
                </td>
                <td valign="top" align="left" class="td_Subtitle">Nature of Contract
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left">
                    <asp:TextBox ID="txtNatureofContract" Enabled="false" CssClass="Text" runat="server"></asp:TextBox>
                </td>
                <td valign="top" align="left" class="td_Subtitle">Customer Name 
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left">
                    <asp:TextBox ID="txtCustomerName" Enabled="false" CssClass="Text" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" class="td_Subtitle">BRANCH
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left">
                    <asp:TextBox ID="txtBRANCH" Enabled="false" CssClass="Text" runat="server"></asp:TextBox>
                </td>
                <td valign="top" align="left" class="td_Subtitle">State
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left">
                    <asp:TextBox ID="txtState" Enabled="false" CssClass="Text" runat="server"></asp:TextBox>
                </td>
                <td valign="top" align="left" class="td_Subtitle">Circle
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left">
                    <asp:TextBox ID="txtcircle" Enabled="false" CssClass="Text" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" class="td_Subtitle">Claim amount 
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left">
                    <asp:TextBox ID="txtClaimamount" Enabled="false" CssClass="Text" runat="server"></asp:TextBox>
                </td>
                <td valign="top" align="left" class="td_Subtitle">Date of filing
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left">
                    <asp:TextBox ID="txtDateoffiling" Enabled="false" CssClass="Text" runat="server"></asp:TextBox>
                </td>
                <td valign="top" align="left" class="td_Subtitle">Court name 
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left">
                    <asp:TextBox ID="txtCourtname" Enabled="false" CssClass="Text" runat="server"></asp:TextBox>
                </td>
            </tr>



            <tr>
                <td valign="top" align="left" class="td_Subtitle">Court Place 
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left">
                    <asp:TextBox ID="txtCourtPlace" Enabled="false" CssClass="Text" runat="server"></asp:TextBox>
                </td>
                <td valign="top" align="left" class="td_Subtitle">case number
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left">
                    <asp:TextBox ID="txtcasenumber" Enabled="false" CssClass="Text" runat="server"></asp:TextBox>
                </td>
                <td valign="top" align="left" class="td_Subtitle">CNR Number 
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left">
                    <asp:TextBox ID="txtCNRNumber" Enabled="false" CssClass="Text" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" class="td_Subtitle">Last Date of hearing
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left">
                    <asp:TextBox ID="LastDateofhearing" Enabled="false" CssClass="Text" runat="server"></asp:TextBox>
                </td>

            </tr>

        </table>
    </asp:Panel>

    <asp:Panel ID="PanelCriminal" CssClass="Pannel" runat="server" Visible="false" GroupingText="Criminal Cases Details">
        <table id="Table1" runat="server" width="100%">
            <tr valign="top" align="left" class="td_Subtitle">
                <td valign="top" align="left" class="td_Subtitle">Police Complaint / FIR No.
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left">
                    <asp:TextBox ID="txtPoliceComplaint" Enabled="false" CssClass="Text" runat="server"></asp:TextBox>
                </td>
                <td valign="top" align="left" class="td_Subtitle">Police Station Name
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left">
                    <asp:TextBox ID="txtPoliceStationName" Enabled="false" CssClass="Text" runat="server"></asp:TextBox>
                </td>

                <td valign="top" align="left" class="td_Subtitle">Case Desription/ Synopsis
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left">
                    <asp:TextBox ID="txtCaseDesription" Enabled="false" CssClass="Text" runat="server"></asp:TextBox>
                </td>
            </tr>

            <tr>
                <td valign="top" align="left" class="td_Subtitle">Date Of Complaint / FIR
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left">
                    <asp:TextBox ID="txtDateOfComplaint" Enabled="false" CssClass="Text" runat="server"></asp:TextBox>
                </td>
                <%--  <td valign="top" align="left" class="td_Subtitle">Against MD/Director/Employee
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left">
                    <asp:TextBox ID="txtAgainst" Enabled="false" CssClass="Text" runat="server"></asp:TextBox>
                </td>--%>
                <td valign="top" align="left" class="td_Subtitle">Provision OF Act Applicable
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left">
                    <asp:TextBox ID="txtProvision" Enabled="false" CssClass="Text" runat="server"></asp:TextBox>
                </td>
                <td valign="top" align="left" class="td_Subtitle">Allegation
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left">
                    <asp:TextBox ID="txtAllegation" Enabled="false" CssClass="Text" runat="server"></asp:TextBox>
                </td>
            </tr>
            <%-- <tr>
              
               
            </tr>--%>
            <tr>
                <td valign="top" align="left" class="td_Subtitle">Advocate name
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left">
                    <asp:TextBox ID="txtAdvocatename" Enabled="false" CssClass="Text" runat="server"></asp:TextBox>
                </td>
                <td valign="top" align="left" class="td_Subtitle">Advocate Contact No.
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left">
                    <asp:TextBox ID="txtAdvocateContact" Enabled="false" CssClass="Text" runat="server"></asp:TextBox>
                </td>
                <td valign="top" align="left" class="td_Subtitle">Email ID
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left">
                    <asp:TextBox ID="txtEmail" Enabled="false" CssClass="Text" runat="server"></asp:TextBox>
                </td>

            </tr>

        </table>
    </asp:Panel>

    <asp:Panel ID="Panel2" CssClass="Pannel" runat="server" GroupingText="Closure Details">
        <table id="tblorder" runat="server" width="100%">
            <tr valign="top" align="left" class="td_Subtitle">
                <td valign="top" align="left" class="td_Subtitle" style="width: 168px;">Disposal Date
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left" class="td_Subtitle">
                    <asp:TextBox ID="txtouOrderDate" TabIndex="7" CssClass="Cal_Text" Text="MM/yyyy/dd"
                        runat="server"></asp:TextBox>
                    <asp:Image ID="IOrderDate" ImageAlign="AbsMiddle" runat="server" ImageUrl="~/Images/cal.gif" /><span
                        style="color: Red">*</span>
                    <ACKT:CalendarExtender ID="CalendarExtender3" runat="server" TargetControlID="txtouOrderDate"
                        Format="MM/yyyy/dd" PopupButtonID="IOrderDate">
                    </ACKT:CalendarExtender>

                </td>

                <td valign="top" align="left" class="td_Subtitle">Order passed 
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left">
                    <asp:DropDownList ID="ddlOrderpassed" TabIndex="10" CssClass="DropWondStyle" runat="server">
                        <asp:ListItem Value="M" Text="Mahindra"></asp:ListItem>
                        <asp:ListItem Value="C" Text="Opposite Party"></asp:ListItem>
                    </asp:DropDownList>
                    <span style="color: Red">*</span>
                </td>

                <td align="left" valign="top" class="td_Subtitle">Mode of  Disposal  
                </td>
                <td align="left" valign="top">:
                </td>
                <td align="left" valign="top">
                    <asp:DropDownList ID="ddlModeofDisposal" TabIndex="10" CssClass="DropWondStyle" runat="server">
                        <%--   <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>--%>
                    </asp:DropDownList>
                    <span style="color: Red">*</span>
                    <asp:UpdateProgress ID="pCS" runat="server" DynamicLayout="true" DisplayAfter="0"
                        AssociatedUpdatePanelID="upCS">
                        <ProgressTemplate>
                            <img src="../../Images/33-1.gif" alt="Processing" width="25px" height="20px" />
                        </ProgressTemplate>
                    </asp:UpdateProgress>
                    <asp:UpdatePanel runat="server" ID="upCS">
                    </asp:UpdatePanel>
                </td>

            </tr>

            <tr>

                <td valign="top" align="left" class="td_Subtitle">ALM NAME
                </td>
                <td align="left" valign="top">:
                </td>
                <td align="left" valign="top">
                    <asp:TextBox ID="txtAlmName" TabIndex="14" CssClass="Text" runat="server"></asp:TextBox>
                </td>

                <td valign="top" align="left" class="td_Subtitle">SLM  Name 
                </td>
                <td align="left" valign="top">:
                </td>
                <td align="left" valign="top" colspan="4">
                    <asp:TextBox ID="txtSlmName" TabIndex="15" CssClass="txtwidth"
                        runat="server"></asp:TextBox>
                </td>
            </tr>


            <tr>
                <td valign="top" align="left" class="td_Subtitle">ALM Remarks 
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left">
                    <asp:TextBox ID="txtAlmRemark" TabIndex="15" CssClass="txtwidth"
                        TextMode="MultiLine" runat="server"></asp:TextBox>
                </td>
                <td valign="top" align="left" class="td_Subtitle">SLM Remarks
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left">
                    <asp:TextBox ID="txtSlamRemark" TabIndex="15" CssClass="txtwidth"
                        TextMode="MultiLine" runat="server"></asp:TextBox>

                </td>
            </tr>
            <tr>
                <td valign="top" align="left" class="td_Subtitle">Document Type
                </td>
                <td valign="top" align="left" width="5px">:
                </td>
                <td valign="top" class="td_Subtitle">
                    <asp:DropDownList ID="ddlDocType" Width="155px" runat="server" AutoPostBack="true"
                        AppendDataBoundItems="true" CssClass="DropWondStyle">
                        <asp:ListItem Text="Please select" Value="0"></asp:ListItem>
                    </asp:DropDownList>
                </td>
                <td align="left" width="5px" valign="top"></td>

                <td valign="top" align="left" class="td_Subtitle">Upload File
                </td>
                <td valign="top" align="left" width="">:
                </td>
                <td valign="top" class="td_Subtitle">

                    <asp:FileUpload ID="fileupload" runat="server" multiple="multiple" />
                    <asp:Button ID="button1" runat="server" OnClick="button1_Click" Text="upload" Width="82px" Style="display: none" />

                </td>
                <td align="left" width="" valign="top"></td>
            </tr>

        </table>



    </asp:Panel>

    <asp:UpdatePanel ID="up1" runat="server">
        <ContentTemplate>
            <asp:Panel ID="PanelFile" runat="server" CssClass="Pannel" GroupingText="Uploaded Files" Visible="false">
                <asp:GridView ID="GridView" Font-Bold="false" EmptyDataText="No Data Found" AutoGenerateColumns="false" Font-Size="9pt"
                    CssClass="GridStyle" runat="server" Width="50%">
                    <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878 "></HeaderStyle>
                    <Columns>
                        <asp:TemplateField HeaderText="Sr.No">
                            <ItemTemplate>
                                <%#Container.DataItemIndex+1 %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="FileName" HeaderText="File Name" />

                        <asp:TemplateField ItemStyle-HorizontalAlign="Center">

                            <ItemTemplate>
                                <asp:LinkButton ID="lnkDelete" runat="server" Text="Delete"
                                    CommandArgument='<%# Eval("FileName") %>'></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:Panel ID="pnlUploadedFile" runat="server" CssClass="Pannel" GroupingText="Uploaded Files" Visible="false">
        <asp:GridView ID="gvFiles" Font-Bold="false" EmptyDataText="No Data Found" AutoGenerateColumns="false" Font-Size="9pt"
            CssClass="GridStyle" runat="server" Width="50%">
            <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878 "></HeaderStyle>
            <Columns>
                <asp:TemplateField HeaderText="Sr.No">
                    <ItemTemplate>
                        <%#Container.DataItemIndex+1 %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Doc Type">
                    <ItemTemplate>
                        <asp:Label runat="server" Text='<%#Eval("DocType") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="File Name">
                    <ItemTemplate>
                        <asp:Label runat="server" Text='<%#Eval("FileName") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="View">
                    <ItemTemplate>
                        <asp:LinkButton ID="lbtnaction" runat="server" CommandArgument='<%# Eval("f_Doc_Filepath") %>' Enabled='<%# Eval("f_Doc_Filepath").ToString() == "" ? false : true %>'
                            CssClass="LinkButton" CommandName="View" OnClick="DownloadFile">View</asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </asp:Panel>
</asp:Content>
