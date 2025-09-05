using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using gridViewHandlingTask.HelperMethods;

namespace gridViewHandlingTask.NewPages
{
    public partial class ClientPerviewPage : System.Web.UI.Page
    {
        #region
        /// <summary>
        /// show the client preview page, to show the client details 
        /// </summary>
        /// <param name="sender">The source of the event Client Preview </param>
        /// <param name="e">the event that happen when user click on this button </param>
        protected void Page_Load(object sender, EventArgs e)
        {
            string sQueryData = Request.QueryString.ToString();


            string sClientIdDecrypt = EncryptionHelper.sDecryptQueryString(sQueryData);

            byte[] bArrDecodedBytes = HttpServerUtility.UrlTokenDecode(sClientIdDecrypt);

            string sDate = Encoding.UTF8.GetString(bArrDecodedBytes);

            NameValueCollection paredQueryString = HttpUtility.ParseQueryString(sDate);
            Dictionary<string, string> dKeyValues = new Dictionary<string, string>();

            foreach(string sKey in paredQueryString.AllKeys)
            {
                dKeyValues[sKey] = paredQueryString[sKey];
            }

            string sClientId = dKeyValues.ContainsKey("ClientId") ? dKeyValues["ClientId"] : null;
            if (!string.IsNullOrEmpty(sClientId))
            {
                int nClientId = Convert.ToInt32(sClientId);

                ucClientPreviewControl.vGetClientDataPreview(nClientId);
            }
        }
        #endregion
    }
}