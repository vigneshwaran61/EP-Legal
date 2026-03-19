<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/LegalEmpolyee.Master"
    AutoEventWireup="true" CodeBehind="CSOA_Recall.aspx.cs" Inherits="AkshPatal.UI.Notice.CSOA_Recall" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="../../CSS/StyleSheet.css" rel="stylesheet" type="text/css" />
    <script language="javascript" type="text/javascript">
        function PopupAssignedResource() {
            var e = document.getElementById("ddlState");
            var stateCode = e.options[e.selectedIndex].value;
            var myArgs = new Array();
            var winSettings = "center:yes;resizable:no;dialogHeight:500px;dialogWidth:700px;";
            var myArgs = window.showModalDialog("Lkp_Branch.aspx?state=" + stateCode, myArgs, winSettings);
            if (myArgs == null) {
            }
            else {
                document.getElementById('ContentPlaceHolder2_txtEntity').value = myArgs[1];
                document.getElementById('ContentPlaceHolder2_hdn_Code').value = myArgs[0];
                document.getElementById('ContentPlaceHolder2_hdn_Type').value = myArgs[2];
            }
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <center class="Label">
        <strong>CUSTOMER STATEMENT OF ACCOUNT - As on Date</strong></center>
    <table width="100%" border="1">
        <tr>
            <td align="left" class="Text">
                SESSION ID
            </td>
            <td align="left" class="Text">
                <asp:TextBox ID="TextBox1" runat="server" Width="228px"></asp:TextBox>
                <%--<input type="text" name="Session_id" value="<%=Session_id%>" >--%>
            </td>
        </tr>
        <tr>
            <td align="left" class="Text">
                NOTICE NAME
            </td>
            <td align="left" class="Text">
                <asp:DropDownList ID="ddlNoticeType" runat="server" Width="150px" CssClass="dropdownlist">
                    <asp:ListItem Text="-- Select Notice --" Value="0"></asp:ListItem>
                    <asp:ListItem Text="Reminder Notice" Value="R"></asp:ListItem>
                    <asp:ListItem Text="Demand Notice" Value="D"></asp:ListItem>
                    <asp:ListItem Text="Recall Notice" Value="C"></asp:ListItem>
                </asp:DropDownList>
                <%--<!--option value="">--Choose--</option-->
								<!-- <option value="R" <%'if notice_name="R" tden%>selected<%'end if%>>Reminder Notice</option>
								<option value="D" <%'if notice_name="D" tden%>selected<%'end if%>>Demand Notice</option> -->
								<option value="C" <%if notice_name="C" tden%>selected<%end if%>>Recall Notice</option>
								</select>	--%>
            </td>
        </tr>
        <tr>
            <td align="left" class="Text">
                PERIOD
            </td>
            <td align="left" class="Text">
                <asp:DropDownList ID="ddlPeriod" runat="server" Width="150px" CssClass="dropdownlist">
                </asp:DropDownList>
                <%--<select name="yyyymm">
					<!--option value="">--Choose--</option-->
				
			<%
			
			sq="select distinct yyyymm from busstarget.dbo.LEGAL_REMAINDER_auto witd (nolock)   "
			set rsr=server.CreateObject("adodb.recordset")
			rsr.open sq,myconn_dly_70
			if not rsr.eof tden
			do while not rsr.eof
				if yyyy=rsr("yyyymm") tden%>
				 <option value="<%=rsr("yyyymm")%>" selected><%=rsr("yyyymm")%></option> 
				<%else%>
				 <option value="<%=rsr("yyyymm")%>" ><%=rsr("yyyymm")%></option> 
				<%end if
			rsr.movenext
			loop
			end if
			set rsr=notding
			%>
			 		
					</select> --%>
            </td>
        </tr>
        <tr>
            <td align="left" class="Text">
                STATE
            </td>
            <td class="Text">
                <asp:DropDownList ID="ddlState" runat="server" Width="150px" CssClass="dropdownlist">
                </asp:DropDownList>
                <%--<%
					if (emp_code="2018" or emp_code="14584"  or emp_code="14890"  or emp_code="0093") tden
						sql="SELECT distinct state,state_des FROM branchdesc witd (nolock)  where rgndes not in('DEACTIVATE')  order by state_des asc"										
					else
						sql="SELECT distinct state,state_des FROM branchdesc witd (nolock)  where branch in (select branch from rights witd (nolock) where username='"& session("userid") &"')  and rgndes not in('DEACTIVATE')  order by state_des asc"										
					end if
					set  reg_rs=server.createobject("adodb.recordset")
					reg_rs.Open sql,myconn_dly  	      
				%>
				<select name="state_des" ><option value="">Select State</option>       
				<%	do while reg_rs.eof=false 					  
					   if state_des=trim(reg_rs.fields("state")) tden 
				%>		<option value="<%=reg_rs("state")%>" selected><%=reg_rs.fields("state_des")%></option>
				<%    else 
				%>		<option value="<%=reg_rs("state")%>"><%=reg_rs.fields("state_des")%></option>
				<%    end if 
					   reg_rs.movenext 
					   loop
					  reg_rs.close	
					 set reg_rs=notding			 		
				%></select>		--%>
            </td>
        </tr>
        <tr>
            <td align="left" class="Text">
                BRANCH
            </td>
            <td align="left" class="Text">
                <asp:TextBox ID="txtBranch" runat="server" Width="150px"></asp:TextBox>
                <asp:LinkButton ID="lnkSelectBranch" runat="server" OnClientClick="PopupAssignedResource(); return false;"
                    Text="Select"></asp:LinkButton>
                <asp:HiddenField ID="hdnBranchCode" />
                <%--<input type="text"  id = "txtbranch1"  name="txtBranch1" value ="<%=Branch%>" size="8" maxlengtd="4">
				<input type="button" name="findbranch" value="Find" onClick="Showhelp()"><b>
				<font face="Verdana" size="2" color='Red'><label  id="branchName">&nbsp;<%=Branch_name%></label></font>
                --%>
            </td>
        </tr>
        <%--<%if stat="RE" tdEN%>--%>
        <tr>
            <td colspan="3">
                <asp:Button ID="btnGenerate1" runat="server" Text="Generate" OnClick="btnGenerate1_Click" />
                <%--<input type="button" value="Generate" name="Save" onclick="funsave1(tdis.name)"> --%>
            </td>
        </tr>
        <%--<%ELSE%>--%>
        <tr>
            <td colspan="3">
                <%--  <input type="button" value="Generate" name="Save" onclick="funsave(tdis.name)"> --%>
            </td>
        </tr>
        <%--	<%END IF%>--%>
    </table>
</asp:Content>
