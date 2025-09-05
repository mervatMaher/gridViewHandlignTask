using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using gridViewHandlingTask.HelperMethods;

namespace gridViewHandlingTask.NewPages
{
    public partial class TestError : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void btnThrowError_Click(object sender, EventArgs e)
        {
            try
            {
                throw new InvalidOperationException("This is a test error for XML logging.");
            }
            catch (Exception ex)
            {
                XmlLogger.vLog(ex);
            }
        }
    }
}