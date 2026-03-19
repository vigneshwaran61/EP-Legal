using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AkshPatal.UserControl
{
    public partial class CommonButton : System.Web.UI.UserControl
    {
        public CommonButton MyControl;
        public delegate void ActionBtnClick(Object sender, EventArgs e);

        public event ActionBtnClick AddClicked;
        public event ActionBtnClick SaveClicked;
        public event ActionBtnClick EditClicked;
        public event ActionBtnClick CancelClicked;
        public event ActionBtnClick QueryClicked;
        public event ActionBtnClick ReportClicked;
        public event ActionBtnClick SearchClicked;
        public event ActionBtnClick HelpClicked;

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void BtnSave_Click(object sender, EventArgs e)
        {

            if (this.SaveClicked != null)
            {
                this.SaveClicked(this, e);

            }

        }

        protected void BtnAdd_Click(object sender, EventArgs e)
        {

            if (this.AddClicked != null)
                this.AddClicked(this, e);

        }

        protected void BtnEdit_Click(object sender, EventArgs e)
        {

            if (this.EditClicked != null)
                this.EditClicked(sender, e);


        }
        protected void BtnReport_Click(object sender, EventArgs e)
        {

            if (this.ReportClicked != null)
                this.ReportClicked(sender, e);

        }
        protected void BtnSearch_Click(object sender, EventArgs e)
        {


            if (this.SearchClicked != null)
                this.SearchClicked(sender, e);


        }
        protected void BtnCancel_Click(object sender, EventArgs e)
        {

            if (this.CancelClicked != null)
                this.CancelClicked(sender, e);

        }
        protected void BtnHelp_Click(object sender, EventArgs e)
        {

            if (this.HelpClicked != null)
                this.HelpClicked(sender, e);
        }
    }
}