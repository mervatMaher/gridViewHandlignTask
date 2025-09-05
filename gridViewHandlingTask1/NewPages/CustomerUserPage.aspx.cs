using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace gridViewHandlingTask.NewPages
{
    public partial class CustomerUserPage : System.Web.UI.Page
    {
        #region
        /// <summary>
        /// Show the home page for customer to show his detials details page 
        /// </summary>
        /// <param name="sender">The source of the event LogInButton. </param>
        /// <param name="e"> the event that happen on the putton </param>
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                int nResponse = Convert.ToInt32(Session["UserId"]);
                ucClientPreviewControl.vGetClientDataPreview(nResponse);
            }
        }
        #endregion
    }
}