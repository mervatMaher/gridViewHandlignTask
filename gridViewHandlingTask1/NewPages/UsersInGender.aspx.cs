using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using gridViewHandlingTask.HelperMethods;

namespace gridViewHandlingTask.NewPages
{
    public partial class UsersInGender : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                int sname = Convert.ToInt32("text");
                try
                {
                    object oVal = GetGlobalResourceObject("UsersInPage", "lblMervat");


                } catch (Exception ex)
                {
                    XmlLogger.vLog(ex);
                }
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect($"~/NewPages/UserDetails.aspx");

        }
    }
}