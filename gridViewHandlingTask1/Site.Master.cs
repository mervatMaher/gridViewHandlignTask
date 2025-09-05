using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using gridViewHandlingTask.HelperMethods;

namespace gridViewHandlingTask
{
    public partial class Site : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                GetData getData = new GetData();

                int nCurrentUserId = Convert.ToInt32(Session["UserId"]);
                var oUserDetails = getData.oGetUserDetails(nCurrentUserId);
                if (Session["UserId"] != null)
                {
                    btnLogInButton.Visible = false;
                    btnLogOut.Visible = true;
                    btnGenderChart.Visible = true;
                    btnUserLanguageChart.Visible = true;

                    if (oUserDetails.sUserTypeDescription == "Admin")
                    {
                        btnGenderChart.Visible = true;
                        btnUserLanguageChart.Visible = true;
                    }
                    else {
                        btnGenderChart.Visible = false;
                        btnUserLanguageChart.Visible = false;
                    }

                    
                } else
                {
                    btnLogInButton.Visible = true;
                    btnLogOut.Visible = false;
                    btnGenderChart.Visible = false;
                    btnUserLanguageChart.Visible = false;
                }
            }
        }

        #region
        /// <summary>
        /// function for set header wtih the name of the user 
        /// </summary>
        /// <param name="mainText"> the main text</param>
        /// <param name="UserName"> user name </param>
        /// <param name="UserTypeDescription">the type of user (admin, teacher or student)</param>
        public void vSetHeader(string sMainText,
            string sUserName,
            string sUserTypeDescription )
        {
            if (sUserName == null)
            {
                lblHeaderText.Text = "";

            } else
            {

                string lblWelcomeHeader = GetGlobalResourceObject("Master", "lblWelcome").ToString();

                lblHeaderText.Text = $"&nbsp; {lblWelcomeHeader}, {sUserName} ({sUserTypeDescription})";
            }
        }
        #endregion

        #region
        /// <summary>
        /// button for user to log out and clear sessions and redirect to login page
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnLogOut_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("/NewPages/LogInPage.aspx");
        }

        #endregion
        #region

        /// <summary>
        /// button to change language to English
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void vEngilshLanguage(object sender, EventArgs e)
        {
            Session["Lang"] = "en";
            Response.Redirect(Request.RawUrl);
        }
        #endregion

        #region
        /// <summary>
        /// button to change language to arabic
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnArabic_Click(object sender, EventArgs e)
        {
           
                Session["Lang"] = "ar";
                Response.Redirect(Request.RawUrl);       
        }

        #endregion

        protected void btnGenderChart_Click(object sender, EventArgs e)
        {
            string sUrl = "/NewPages/UsersInGender.aspx";
            Response.Redirect(sUrl);
        }

        protected void btnUserLanguageChart_Click(object sender, EventArgs e)
        {
            string sUrl = "/NewPages/UserLanguages.aspx";
            Response.Redirect(sUrl);
        }

        protected void btnLogInButton_Click(object sender, EventArgs e)
        {
            string sUrl = "/NewPages/LogInPage.aspx";
            Response.Redirect(sUrl);
        }

    }
}