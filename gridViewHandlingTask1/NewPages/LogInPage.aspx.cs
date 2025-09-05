using gridViewHandlingTask.DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using gridViewHandlingTask.Dtos;
using gridViewHandlingTask.HelperMethods;
using Resources;

namespace gridViewHandlingTask.NewPages
{
    public partial class LogInPage : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        #region
        /// <summary>
        /// Handles the login button click event.
        /// </summary>
        /// <param name="sender">  The source of the event (the Add button). </param>
        /// <param name="e"> Event data for the click event. </param>
        protected void vLogIn(object sender, EventArgs e)
        {
            DataAccess dataAccess = new DataAccess();
            GetData getData = new GetData();
            string sSqlProcedureQuery = "userLogIn";

            SqlParameter[] spParameters = new SqlParameter[]
            {
                new SqlParameter ("@UserName", tbUserName.Text),
                new SqlParameter ("@Password", tbPassword.Text)
            };

            DataTable dtResult = dataAccess.dtExecuteSelectWithParams(sSqlProcedureQuery, CommandType.StoredProcedure, spParameters);
            if (dtResult.Rows.Count == 0)
            {
                //lblResultMessage.Text = GetGlobalResourceObject("demo", "lblPassword").ToString();
                lblResultMessage.Visible = true;
                return;

            }

            DataRow drDataRow = dtResult.Rows[0];

            LogInDto LogInData = new LogInDto
            {
                nId = Convert.ToInt32(drDataRow["ClientId"]),
                sClientName = drDataRow["ClientName"].ToString(),
                sClientUserName = drDataRow["ClientUserName"].ToString(),
            };

            Session["UserId"] = LogInData.nId;
            
            ClientDto userData = getData.oGetUserDetails(LogInData.nId);
                  
            if (userData.sUserTypeDescription == "Admin")
            {
                Response.Redirect($"~/NewPages/UserDetails.aspx");

            }

            Response.Redirect($"~/NewPages/CustomerUserPage.aspx");

        }
        #endregion

        protected void vEngilshLanguage(object sender, EventArgs e)
        {
            Session["Lang"] = "en";
            Response.Redirect(Request.RawUrl);
            //Server.Transfer(Request.FilePath);
        }

        protected void vArabicLanguage(object sender, EventArgs e)
        {
            Session["Lang"] = "ar";
            Response.Redirect(Request.RawUrl);
            //Server.Transfer(Request.FilePath);
        }

    }
}