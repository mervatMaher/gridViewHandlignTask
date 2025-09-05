using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;
using System.Web.UI;
using gridViewHandlingTask.HelperMethods;

namespace gridViewHandlingTask
{
    public class Global : System.Web.HttpApplication
    {
        protected void Application_AcquireRequestState(object sender, EventArgs e)
        {
   
            if (Context.Handler is IRequiresSessionState || Context.Handler is IReadOnlySessionState)
            {
                if (Context.Handler is Page page)
                {
                    string lang = "en"; 

                    if (Session["Lang"] != null)
                        lang = Session["Lang"].ToString();

                    if (lang == "ar")
                    {

                        lang = "ar-EG";
                        page.Theme = "RTLTheme";
                    }
                    else
                    {
                        page.Theme = "LTRTheme";
                    }

                    Thread.CurrentThread.CurrentCulture = new CultureInfo(lang);
                    Thread.CurrentThread.CurrentUICulture = new CultureInfo(lang);

                }
              
            }
        }

        protected void Application_Error(object sender, EventArgs e)
        {
            Exception ex = Server.GetLastError();
            if(ex is HttpUnhandledException && ex.InnerException != null)
            {
                ex = ex.InnerException;
            } 
       
            XmlLogger.vLog(ex);

            Server.ClearError();
            Response.Redirect("~/NewPages/ErrorPage.aspx");
        }


    }
}