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
    public partial class EmployeeStateLink : System.Web.UI.Page
    {
        EmployeeStateLinkBal objbal = null;
        EmployeeStateLinkBO objEmpStateLnkBo = null;
        UserLoginBO objuserLogin = null;
        string EmpCode = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                txtEntity.Attributes.Add("readonly", "true");
                ((Label)this.Master.FindControl("lblErrormsg")).Text = "";
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            string Err = string.Empty;
            objbal = new EmployeeStateLinkBal();
            try
            {
                if (txtEntity.Text != "")
                {
                    IFormatProvider format = new CultureInfo("en-US");
                    DataTable dt = ((DataTable)Session["DATA_STATE_LINK"]);
                    DataColumn[] columns = new DataColumn[1];
                    columns[0] = dt.Columns["StateCode"];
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
                            dr["StateID"] = -1;
                            dr["StateCode"] = gr.Cells[1].Text.ToString();
                            dr["StateName"] = gr.Cells[2].Text.ToString();
                            dr["stateSNCd"] = lblStateSnCd.Text;

                            dr["Active"] = true;

                            dt.Rows.Add(dr);

                        }
                    }
                    gvStateRight.Visible = true;
                    gvStateRight.DataSource = dt;
                    gvStateRight.DataBind();
                    DataTable results = objbal.GetState(ref Err);

                    DataColumn[] columns1 = new DataColumn[1];
                    columns1[0] = results.Columns["StateCode"];
                    results.PrimaryKey = columns1;
                    Session["DATA"] = results;

                    foreach (DataRow row in dt.Rows)
                    {
                        results.Rows.Remove(results.Rows.Find(row["StateCode"].ToString()));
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
            objbal = new EmployeeStateLinkBal();
            try
            {
                DataTable dt = ((DataTable)Session["DATA_STATE_LINK"]);
                DataColumn[] columns = new DataColumn[1];
                columns[0] = dt.Columns["StateCode"];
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

                DataTable results = objbal.GetState(ref Err);
                DataColumn[] columns1 = new DataColumn[1];
                columns[0] = results.Columns["StateCode"];
                results.PrimaryKey = columns;
                Session["DATA"] = results;

                foreach (DataRow row in dt.Rows)
                {
                    results.Rows.Remove(results.Rows.Find(row["StateCode"].ToString()));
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

        public void GetMappedState()
        {
            string Err = string.Empty;
            objbal = new EmployeeStateLinkBal();
            try
            {
                EmpCode = hdn_Code.Value;
                DataTable dt = objbal.GetStateMapped(EmpCode, ref Err);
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
            objbal = new EmployeeStateLinkBal();
            try
            {
                EmpCode = hdn_Code.Value;
                DataTable results = objbal.GetStateMapped(EmpCode, ref Err);

                DataColumn[] columns1 = new DataColumn[1];
                columns1[0] = results.Columns["StateCode"];
                results.PrimaryKey = columns1;

                DataTable dtAllState = objbal.GetState(ref Err);
                DataColumn[] columns = new DataColumn[1];
                columns[0] = dtAllState.Columns["StateCode"];
                dtAllState.PrimaryKey = columns;

                foreach (DataRow row in results.Rows)
                {
                    if (dtAllState.Rows.Contains(row["StateCode"].ToString()))
                        dtAllState.Rows.Remove(dtAllState.Rows.Find(row["StateCode"].ToString()));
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

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {

                if (txtEntity.Text != "")
                {
                    GetMappedState();
                    GetUnMappedState();
                    btnAdd.Visible = true;
                    btnRemove.Visible = true;
                    btnSave.Visible = true;
                    btnCancel.Visible = true;
                }
                else
                {
                    // Session["DATA"] = null;
                    // Session["DATA_STATE_LINK"] = null;  
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please Select Entity";
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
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
            objbal = new EmployeeStateLinkBal();
            objEmpStateLnkBo = new EmployeeStateLinkBO();
            objuserLogin = new UserLoginBO();
            objuserLogin = (UserLoginBO)Session["UserLogin"];
            try
            {
                if (txtEntity.Text != "")
                {
                    EmpCode = hdn_Code.Value;
                    DataTable existingSet = objbal.GetStateMapped(EmpCode, ref Err);

                    DataColumn[] columns = new DataColumn[1];
                    columns[0] = existingSet.Columns["StateCode"];
                    existingSet.PrimaryKey = columns;

                    DataTable currentSet = (DataTable)Session["DATA_STATE_LINK"];
                    DataColumn[] c = new DataColumn[1];
                    c[0] = currentSet.Columns["StateCode"];
                    currentSet.PrimaryKey = c;

                    foreach (DataRow row in existingSet.Rows)
                    {
                        if (!currentSet.Rows.Contains(row["StateCode"]))
                        {
                            // update

                            objEmpStateLnkBo.EntityID = EmpCode;
                            objEmpStateLnkBo.StateCode = row["StateCode"].ToString();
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
                        if (row["StateID"].ToString().Equals("-1"))
                        {
                            // insert

                            objEmpStateLnkBo.HrisCd = EmpCode;
                            objEmpStateLnkBo.EntityID = EmpCode;
                            objEmpStateLnkBo.EntityName = txtEntity.Text.Trim();
                            objEmpStateLnkBo.StateSNCd = row["stateSNCd"].ToString();
                            objEmpStateLnkBo.StateCode = row["StateCode"].ToString();
                            objEmpStateLnkBo.StateName = row["StateName"].ToString();
                            objEmpStateLnkBo.Active = true;
                            objEmpStateLnkBo.ActiveFrom = DateTime.Now;
                            objEmpStateLnkBo.ActiveTill = DateTime.MinValue;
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
            }
            catch (Exception ex)
            {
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
    }
}