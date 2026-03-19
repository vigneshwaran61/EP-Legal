using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Globalization;
using BusinessAnalysis;
using BusinessObject;

namespace AkshPatal.UI
{
    public partial class AdvocateBranchLink : System.Web.UI.Page
    {
        AdvocateBranchLinkBal objbal = null;
        AdvocateBranchLinkBO objEmpStateLnkBo = null;
        UserLoginBO objuserLogin = null;
        string EmpCode = string.Empty;

        string JuriID = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            //ViewState["PreviousPage"] = Request.UrlReferrer;
            //if (ViewState["PreviousPage"] == null)
            //{
            //    ExceptionLog.DefaultRoutes();
            //    Response.RedirectToRoute("Error");
            //    return;
            //}

            try
            {
                txtEntity.Attributes.Add("readonly", "true");
                ((Label)this.Master.FindControl("lblErrormsg")).Text = "";

                if (!IsPostBack)
                {
                    BindStateDtl();
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            string Err = string.Empty;
            objbal = new AdvocateBranchLinkBal();
            try
            {
                if (txtEntity.Text != "")
                {
                    IFormatProvider format = new CultureInfo("en-US");
                    DataTable dt = ((DataTable)Session["DATA_STATE_LINK"]);
                    DataColumn[] columns = new DataColumn[1];
                    columns[0] = dt.Columns["JuriID"];
                    dt.PrimaryKey = columns;

                    foreach (GridViewRow gr in gvStateAll.Rows)
                    {
                        CheckBox cb = gr.Cells[0].FindControl("chkSelect") as CheckBox;
                        Label lblStateSnCd = gr.Cells[3].FindControl("lblStateSnCd") as Label;
                        if (cb.Checked)
                        {
                            if (dt.Rows.Contains(gr.Cells[1].Text.ToString()))
                                continue;
                            DataRow dr = dt.NewRow();
                            dr["ID"] = -1;
                            dr["JuriID"] = gr.Cells[1].Text.ToString();
                            dr["JuriDesc"] = gr.Cells[2].Text.ToString();
                            //dr["stateSNCd"] = lblStateSnCd.Text;

                            dr["Active"] = true;

                            dt.Rows.Add(dr);

                        }
                    }
                    gvStateRight.Visible = true;
                    gvStateRight.DataSource = dt;
                    gvStateRight.DataBind();
                    DataTable results = objbal.GetState(Convert.ToInt32(ddl_State.SelectedValue));

                    DataColumn[] columns1 = new DataColumn[1];
                    columns1[0] = results.Columns["JuriID"];
                    results.PrimaryKey = columns1;
                    Session["DATA"] = results;

                    foreach (DataRow row in dt.Rows)
                    {
                        results.Rows.Remove(results.Rows.Find(row["JuriID"].ToString()));
                    }
                    gvStateAll.DataSource = results;
                    gvStateAll.DataBind();
                    Session["DATA"] = results;
                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please Select Entity";
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                }
            }
            catch (Exception ex)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        protected void btnRemove_Click(object sender, EventArgs e)
        {
            string Err = string.Empty;
            objbal = new AdvocateBranchLinkBal();
            try
            {
                DataTable dt = ((DataTable)Session["DATA_STATE_LINK"]);
                DataColumn[] columns = new DataColumn[1];
                columns[0] = dt.Columns["JuriID"];
                dt.PrimaryKey = columns;

                foreach (GridViewRow gr in gvStateRight.Rows)
                {
                    CheckBox cb = gr.Cells[0].FindControl("chkSelect") as CheckBox;
                    if (cb.Checked)
                    {
                        dt.Rows.Remove(dt.Rows.Find(gr.Cells[1].Text.ToString()));
                        cb.Checked = false;
                    }
                }

                gvStateRight.DataSource = (DataTable)Session["DATA_STATE_LINK"];
                gvStateRight.DataBind();

                DataTable results = objbal.GetState(Convert.ToInt32(ddl_State.SelectedValue));
                DataColumn[] columns1 = new DataColumn[1];
                columns[0] = results.Columns["JuriID"];
                results.PrimaryKey = columns;
                Session["DATA"] = results;

                foreach (DataRow row in dt.Rows)
                {
                    results.Rows.Remove(results.Rows.Find(row["JuriID"].ToString()));
                }
                Session["DATA"] = results;
                gvStateAll.DataSource = results;
                gvStateAll.DataBind();
            }
            catch (Exception ex)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;

                ExceptionLog.LogException(ex, ex.Source);
            }
        }        

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {

                if (txtEntity.Text == "")
                {
                    // Session["DATA"] = null;
                    // Session["DATA_STATE_LINK"] = null;  
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please Select Advocate";
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                }
                else if (ddl_State.SelectedIndex == 0)
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please Select State";
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                }
                else
                {
                    GetMappedState();
                    GetUnMappedState();
                    btnAdd.Visible = true;
                    btnRemove.Visible = true;
                    btnSave.Visible = true;
                    btnCancel.Visible = true;
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            IFormatProvider format = new CultureInfo("en-US");
            string Err = string.Empty;
            objbal = new AdvocateBranchLinkBal();
            objEmpStateLnkBo = new AdvocateBranchLinkBO();
            objuserLogin = new UserLoginBO();
            objuserLogin = (UserLoginBO)Session["UserLogin"];
            try
            {
                if (txtEntity.Text != "")
                {
                    JuriID = hdn_Code.Value;
                    DataTable existingSet = objbal.GetStateMapped(JuriID, Convert.ToInt32(ddl_State.SelectedValue), ref Err);

                    DataColumn[] columns = new DataColumn[1];
                    columns[0] = existingSet.Columns["JuriID"];
                    existingSet.PrimaryKey = columns;

                    DataTable currentSet = (DataTable)Session["DATA_STATE_LINK"];
                    DataColumn[] c = new DataColumn[1];
                    c[0] = currentSet.Columns["JuriID"];
                    currentSet.PrimaryKey = c;

                    foreach (DataRow row in existingSet.Rows)
                    {
                        if (!currentSet.Rows.Contains(row["JuriID"]))
                        {
                            // update

                            objEmpStateLnkBo.StateCode = row["JuriID"].ToString();
                            objEmpStateLnkBo.StateName = row["JuriDesc"].ToString();
                            objEmpStateLnkBo.Active = false;
                            objEmpStateLnkBo.UpdatedId = objuserLogin.EntityID;
                            objEmpStateLnkBo.UpdatedType = objuserLogin.EntityType;
                            objEmpStateLnkBo.UpdatedIP = Request.UserHostAddress;
                            objEmpStateLnkBo.UpdatedBy = objuserLogin.username;
                            objEmpStateLnkBo.UpdatedByUName = objuserLogin.EntityName;
                            objEmpStateLnkBo.SessionID = Convert.ToInt32(objuserLogin.SessionId);
                            objEmpStateLnkBo.FormCode = objuserLogin.FormCode;

                            int result = objbal.UPDATE_STATE_HEAD(objEmpStateLnkBo, ref Err);
                        }
                    }

                    foreach (DataRow row in currentSet.Rows)
                    {
                        if (row["ID"].ToString().Equals("-1"))
                        {
                            // insert

                            //objEmpStateLnkBo.HrisCd = EmpCode;
                            //objEmpStateLnkBo.EntityID = EmpCode;
                            objEmpStateLnkBo.AD_ID = Convert.ToInt32(hdn_Type.Value);
                            objEmpStateLnkBo.AD_SequenceNo = hdn_Code.Value;
                            objEmpStateLnkBo.StateCode = row["JuriID"].ToString();
                            objEmpStateLnkBo.StateName = row["JuriDesc"].ToString();
                            objEmpStateLnkBo.Active = true;                           
                            objEmpStateLnkBo.CreatedID = objuserLogin.EntityID;
                            objEmpStateLnkBo.CreatedType = objuserLogin.EntityType;
                            objEmpStateLnkBo.CreatedIP = Request.UserHostAddress;
                            objEmpStateLnkBo.CreatedBy = objuserLogin.username;
                            objEmpStateLnkBo.CreatedByUname = objuserLogin.EntityName;
                            objEmpStateLnkBo.SessionID = Convert.ToInt32(objuserLogin.SessionId);
                            objEmpStateLnkBo.FormCode = objuserLogin.FormCode;

                            int result = objbal.SAVE_STATE_HEAD(objEmpStateLnkBo, ref Err);
                        }
                    }

                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "States linked to Employee successfully";
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    Clear();
                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please Select Entity";
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                }
            }
            catch (Exception ex)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message;
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;

                ExceptionLog.LogException(ex, ex.Source);
            }
        }
        
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                Clear();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        public void GetMappedState()
        {
            string Err = string.Empty;
            objbal = new AdvocateBranchLinkBal();
            try
            {
                JuriID = hdn_Code.Value;
                DataTable dt = objbal.GetStateMapped(JuriID, Convert.ToInt32(ddl_State.SelectedValue), ref Err);
                gvStateRight.DataSource = dt;
                gvStateRight.DataBind();
                Session["DATA_STATE_LINK"] = dt;
                gvStateRight.Visible = true;

            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();

                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        public void GetUnMappedState()
        {
            string Err = string.Empty;
            objbal = new AdvocateBranchLinkBal();
            try
            {
                JuriID = hdn_Code.Value;
                DataTable results = objbal.GetStateMapped(JuriID, Convert.ToInt32(ddl_State.SelectedValue), ref Err);

                DataColumn[] columns1 = new DataColumn[1];
                columns1[0] = results.Columns["JuriID"];
                results.PrimaryKey = columns1;

                DataTable dtAllState = objbal.GetState(Convert.ToInt32(ddl_State.SelectedValue));
                DataColumn[] columns = new DataColumn[1];
                columns[0] = dtAllState.Columns["JuriID"];
                dtAllState.PrimaryKey = columns;

                foreach (DataRow row in results.Rows)
                {
                    if (dtAllState.Rows.Contains(row["JuriID"].ToString()))
                        dtAllState.Rows.Remove(dtAllState.Rows.Find(row["JuriID"].ToString()));
                }

                Session["DATA"] = dtAllState;
                gvStateAll.DataSource = dtAllState;
                gvStateAll.DataBind();
                gvStateAll.Visible = true;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();

                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        public void BindStateDtl()
        {
            string Err = string.Empty;
            try
            {
                objbal = new AdvocateBranchLinkBal();
                DataTable dt = objbal.BindStateDtl();
                ddl_State.DataValueField = "StateId";
                ddl_State.DataTextField = "StateName";
                ddl_State.Items.Add(new ListItem("Please select", "0"));
                ViewState["State"] = dt;
                ddl_State.DataSource = dt;
                ddl_State.DataBind();
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();

                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        public void Clear()
        {
            try
            {
                btnAdd.Visible = false;
                btnRemove.Visible = false;
                btnSave.Visible = false;
                btnCancel.Visible = false;
                gvStateAll.Visible = false;
                gvStateRight.Visible = false;
                txtEntity.Text = "";
                hdn_Code.Value = "";
                hdn_Type.Value = "";
                Session["DATA"] = null;
                Session["DATA_STATE_LINK"] = null;

                //Added By Kunal on 03052016
                ddl_State.SelectedIndex = 0;
                //Added By Kunal on 03052016
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }
    }
}