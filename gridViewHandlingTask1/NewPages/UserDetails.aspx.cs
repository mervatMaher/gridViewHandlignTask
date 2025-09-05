using gridViewHandlingTask.DataAccessLayer;
using gridViewHandlingTask.Dtos;
using gridViewHandlingTask.HelperMethods;
using gridViewHandlingTask.ViewModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using static System.Net.Mime.MediaTypeNames;
using gridViewHandlingTask.UserControls;
using System.Text;
using System.Security.Policy;
using System.Configuration;

namespace gridViewHandlingTask.NewPages
{
    public partial class UserDetails : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string sUserStringTest = Session["User"].ToString();
                try
                {
                    int nCurrentUserId = Convert.ToInt32(Session["UserId"]);
                    if (nCurrentUserId != 0)
                    {
                        GetData getData = new GetData();
                        ClientDto userData = getData.oGetUserDetails(nCurrentUserId);
                        string sCurrentName = userData.sClientName;
                        string sCurrentUserName = userData.sClientUserName;
                        string sCurrentUserType = userData.sUserTypeDescription;

                        ((Site)Master).vSetHeader("User Details", sCurrentName, sCurrentUserName);
                    }

                    vLoadUsers(nCurrentUserId);
                    vLoadGenders();

                }
                catch (Exception ex)
                {
                    XmlLogger.vLog(ex);
                }
               
            }
        }

        #region 
        /// <summary>
        /// get the admin sort any column he want and by order Asc or Desc 
        /// </summary>
        /// <param name="sender">The source of the event (Sort Button). </param>
        /// <param name="e">Event data associated with the click event.</param>


        protected void gvUserData_Sorting(object sender, GridViewSortEventArgs e)
        {
            gvUserData.EditIndex = -1;

            GetData getData = new GetData();
            string sSortedColumn = e.SortExpression;
            string sSortOrder = "ASC";

            string prevColumn = ViewState["SortColumn"] as string;
            string prevOrder = ViewState["SortOrder"] as string;

            if (!string.IsNullOrEmpty(prevColumn) && prevColumn == sSortedColumn && prevOrder == "ASC")
            {
                sSortOrder = "DESC";
            } else
            {
                sSortOrder = "ASC";
            }


            ViewState["SortColumn"] = sSortedColumn;
            ViewState["SortOrder"] = sSortOrder;


            List<ClientDto> sortedClients = getData.SortClientColumn(sSortedColumn, sSortOrder);
            ViewState["SortedClients"] = sortedClients;

            gvUserData.DataSource = sortedClients;
            gvUserData.DataBind();
        }
        #endregion
        #region
        /// <summary>
        /// Handles the search button click event. Retrieves users based on entered username and selected gender,
        /// then binds the result to the GridView.
        /// </summary>
        /// <param name="sender"> The source of the event (Search Button). </param>
        /// <param name="e"> Event data associated with the click event. </param>
        /// 
        protected void vSearchButtonClick(object sender, EventArgs e)
        {
            GetData getData = new GetData();
            string sUserName = tbSearchUserName.Text;
            int? nGenderId = null;
            if (!string.IsNullOrEmpty(ddlGender.SelectedValue))
            {
                nGenderId = Convert.ToInt32(ddlGender.SelectedValue);
            }

            List<ClientDto> result = getData.sNewSearchEngine(sUserName, nGenderId);


            if (result != null && result.Count > 0)
            {
                gvUserData.DataSource = result;
                gvUserData.DataBind();
                lblResultSearchMessage.Text = "";
            }
            else
            {
                gvUserData.DataSource = null;
                gvUserData.DataBind();
                lblResultSearchMessage.Text = GetGlobalResourceObject("AddClientForm", "lblNoUserWithThisName").ToString();
                btnTriggerButton.Visible = false;

            }

        }
        #endregion
        #region
        /// <summary>
        /// Handles the Delete Selected Users button click event 
        /// , by looping on the checked checkboxes for specific users in the GridView,
        /// </summary>
        /// <param name="sender"> the source of the event (Delete button) </param>
        /// <param name="e"> event data associated with the click event </param>
        /// 

        protected void btnConfirmDelete_Click(object sender, EventArgs e)
        {
            List<int> nlSelectedIds = new List<int>();
            GetData getData = new GetData();

            foreach (GridViewRow row in gvUserData.Rows)
            {
                CheckBox cbUserId = (CheckBox)row.FindControl("cbUserIdCheckBox");
                HiddenField hdnClientId = (HiddenField)row.FindControl("hdnClientId");

                if (cbUserId != null && cbUserId.Checked && hdnClientId != null)
                {

                    int nClientId = Convert.ToInt32(hdnClientId.Value);
                    nlSelectedIds.Add(nClientId);
                }
            }

            foreach (int nClientId in nlSelectedIds)
            {
                getData.bDeleteUser(nClientId);
            }

            int nCurrentUserId = Convert.ToInt32(Session["UserId"]);
            vLoadUsers(nCurrentUserId);
        }

        #endregion
        #region
        /// <summary>
        /// Loads all users except the current user into the GridView.
        /// </summary>
        /// <param name="nCurrentUserId"> the id of the specific current user </param>
        public void vLoadUsers(int nCurrentUserId)
        {
            GetData getData = new GetData();
            List<ClientDto> loUsers = getData.GetAllUsersExceptCurrent(nCurrentUserId);
            if (loUsers != null)
            {
                gvUserData.DataSource = loUsers;
                gvUserData.DataBind();
            }

            if (loUsers == null)
            {
                gvUserData.Visible = false;

                lblNoUsersMessage.Text = "There is No Users Yet";
                lblNoUsersMessage.Visible = true;
                btnTriggerButton.Visible = false;
            }
        }
        #endregion
        #region
        /// <summary>
        /// Loads all the genders and bind it into the dropdown list for user selection.
        /// </summary>
        public void vLoadGenders()
        {
            GetData getData = new GetData();
            var Result = getData.GetGenderlist();
            if (Result != null) {
                ddlGender.DataSource = Result;
                ddlGender.DataTextField = "sGenderDescription";
                ddlGender.DataValueField = "nGenderId";
                ddlGender.DataBind();

                string sSelectedText = GetGlobalResourceObject("UserDetails", "SelectedList").ToString();
                ddlGender.Items.Insert(0, new ListItem(sSelectedText, ""));
            }

        }
        #endregion
        #region
        /// <summary>
        /// Load dropdowns when row is in Edit mode
        /// </summary>
        /// <param name="sender"> The source of the event (GridView).</param>
        /// <param name="e"> Provides data for the GridViewRowEventArgs event. </param>
        protected void vUserDataRowDataBound(object sender, GridViewRowEventArgs e)
        {
            GetData getData = new GetData();
            int nCurrentUserId = Convert.ToInt32(Session["UserId"]);
            ClientDto CurrentUser = getData.oGetUserDetails(nCurrentUserId);
            string sCurrentUserType = CurrentUser.sUserTypeDescription;

            // putting the clientId in row attributes in html so js could read it
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string sClientId = gvUserData.DataKeys[e.Row.RowIndex].Value.ToString();
                e.Row.Attributes["clientId"] = sClientId;
            }

            if (e.Row.RowType == DataControlRowType.DataRow &&
                e.Row.RowState.HasFlag(DataControlRowState.Edit))
            {
                TextBox tbDateOfBirth = (TextBox)e.Row.FindControl("tbDateOfBirth");
                if (tbDateOfBirth != null)
                {
                    tbDateOfBirth.Attributes["max"] = DateTime.Now.ToString("yyyy-MM-dd");

                }

                ClientDto currentItem = (ClientDto)e.Row.DataItem;
                DropDownList ddlGender = (DropDownList)e.Row.FindControl("ddlGender");
                if (ddlGender != null)
                {
                    ddlGender.DataSource = getData.GetGenderlist();
                    ddlGender.DataTextField = "sGenderDescription";
                    ddlGender.DataValueField = "nGenderId";
                    ddlGender.DataBind();

                    string selectText = GetGlobalResourceObject("UserDetails", "SelectedList").ToString();
                    ddlGender.Items.Insert(0, new ListItem(selectText, ""));
                    ddlGender.SelectedIndex = 0;

                    if (currentItem != null)
                    {
                        ddlGender.SelectedValue = currentItem.nGenderId.ToString();
                    }


                    foreach (ListItem item in ddlGender.Items)
                    {
                        if (string.IsNullOrWhiteSpace(item.Value)) continue;

                        if (item.Text == "Male")
                            item.Text = GetGlobalResourceObject("ClientPreview", "lblClientGenderMale").ToString();
                        else if (item.Text == "Female")
                            item.Text = GetGlobalResourceObject("ClientPreview", "lblClientGenderFemale").ToString();
                    }
                }

                DropDownList ddlLanguage = (DropDownList)e.Row.FindControl("ddlLanguage");

                if (ddlLanguage != null) {
                    ddlLanguage.DataSource = getData.GetLanguageList();
                    ddlLanguage.DataTextField = "sLanguageDescription";
                    ddlLanguage.DataValueField = "nLanguageId";
                    ddlLanguage.DataBind();

                    string selectText = GetGlobalResourceObject("UserDetails", "SelectedList").ToString();
                    ddlLanguage.Items.Insert(0, new ListItem(selectText, ""));

                    ddlLanguage.SelectedIndex = 0;

                    if (currentItem != null)
                        ddlLanguage.SelectedValue = currentItem.nLanguageId.ToString();

                    foreach (ListItem item in ddlLanguage.Items)
                    {
                        if (string.IsNullOrWhiteSpace(item.Value)) continue;
                        if (item.Text == "Arabic")
                            item.Text = GetGlobalResourceObject("ClientPreview", "lblClientLanguageArabic").ToString();
                        else if (item.Text == "English")
                            item.Text = GetGlobalResourceObject("ClientPreview", "lblClientLanguageEnglish").ToString();
                        else
                        {
                            item.Text = GetGlobalResourceObject("ClientPreview", "lblClientLanguageMath").ToString();

                        }
                    }

                }

                DropDownList ddlUserType = (DropDownList)e.Row.FindControl("ddlUserType");

                if (ddlUserType != null)
                {

                    ddlUserType.DataSource = getData.GetUserTypeListExceptAdmins(sCurrentUserType);
                    ddlUserType.DataTextField = "sUserTypeDescription";
                    ddlUserType.DataValueField = "nUserTypeId";
                    ddlUserType.DataBind();

                    string selectText = GetGlobalResourceObject("UserDetails", "SelectedList").ToString();

                    ddlUserType.Items.Insert(0, new ListItem(selectText, ""));
                    ddlUserType.SelectedIndex = 0;

                    if (currentItem != null)
                        ddlUserType.SelectedValue = currentItem.nUserTypeId.ToString();

                    foreach (ListItem item in ddlUserType.Items)
                    {
                        if (string.IsNullOrWhiteSpace(item.Value)) continue;
                        if (item.Text == "Admin")
                            item.Text = GetGlobalResourceObject("ClientPreview", "lblClientUserTypeAdmin").ToString();
                        else if (item.Text == "Student")
                            item.Text = GetGlobalResourceObject("ClientPreview", "lblClientUserTypeStudent").ToString();
                        else
                        {
                            item.Text = GetGlobalResourceObject("ClientPreview", "lblClientUserTypeTeacher").ToString();

                        }
                    }
                }

            }

        }
        #endregion
        #region
        /// <summary>
        /// Handles the GridView's RowEditing event to set the edit index and reload the users.
        /// </summary>
        /// <param name="sender"> The source of the event (GridView control). </param>
        /// <param name="e"> Provides data for the RowEditing event, including the index of the row to edit. </param>
        protected void vUserDataRowEditing(object sender, GridViewEditEventArgs e)
        {

            gvUserData.EditIndex = e.NewEditIndex;

            if (ViewState["SortedClients"] != null)
            {
                gvUserData.DataSource = (List<ClientDto>)ViewState["SortedClients"];
            }
            else
            {
                int nCurrentUserId = Convert.ToInt32(Session["UserId"]);
                GetData getData = new GetData();
                gvUserData.DataSource = getData.GetAllUsersExceptCurrent(nCurrentUserId);
            }

            gvUserData.DataBind();

        }
        #endregion
        #region
        /// <summary>
        /// Handles the GridView RowCancelingEdit event by resetting the EditIndex
        /// and reloading the original user data to exit edit mode.
        /// </summary>
        /// <param name="sender"> The source of the event (GridView control). </param>
        /// <param name="e"> Provides data for the RowCancelingEdit event. </param>
        protected void vUserDataRowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GetData getData = new GetData();
            gvUserData.EditIndex = -1;

            //int nCurrentUserId = Convert.ToInt32(Session["UserId"]);
            //vLoadUsers(nCurrentUserId);

            string sSortedColumn = ViewState["SortColumn"] as string;
            string sOrderBy = ViewState["SortOrder"] as string;

            if (!string.IsNullOrEmpty(sSortedColumn) && !string.IsNullOrEmpty(sOrderBy))
            {
                gvUserData.DataSource = ViewState["SortedClients"];

            } else
            {
                int nCurrentUserId = Convert.ToInt32(Session["UserId"]);
                List<ClientDto> loUsers = getData.GetAllUsersExceptCurrent(nCurrentUserId);
                gvUserData.DataSource = loUsers;
            }
            gvUserData.DataBind();
        }
        #endregion
        #region
        /// <summary>
        /// Handles the GridView RowUpdating event to update user data.
        /// </summary>
        /// <param name="sender"> The source of the event (GridView control).  </param>
        /// <param name="e"> Provides data for the RowCancelingEdit event. </param>
        protected void vUserDataRowUpdating(object sender, GridViewUpdateEventArgs e)
        {

            GetData getData = new GetData();
            int nUserId = Convert.ToInt32(gvUserData.DataKeys[e.RowIndex].Value);

            GridViewRow gvrRow = gvUserData.Rows[e.RowIndex];

            gvUserData.DataBind();
            // getting out the data that user put it in 
            string sClientName = (((TextBox)gvrRow.FindControl("tbClientName")).Text).Trim();
            string sClientUserName = (((TextBox)gvrRow.FindControl("tbClientUserName")).Text).Trim();

            bool bChechExistUser = getData.bCheckIfUserNameExists(sClientUserName, nUserId);
            Label lblExistUserMessage = ((Label)gvrRow.FindControl("lblMessageExistUserName"));
            if (bChechExistUser)
            {
                lblExistUserMessage.Text = "User Name already exists, please choose another one!!";
                lblExistUserMessage.Visible = true;
                return;
            }

            DateTime dtDateOfBirth = Convert.ToDateTime(((TextBox)gvrRow.FindControl("tbDateOfBirth")).Text);

            Label lblDateOfBirthMessage = ((Label)gvrRow.FindControl("lblMessagedateOfBirth"));

            if (dtDateOfBirth > DateTime.Today)
            {
                lblDateOfBirthMessage.Text = "The date must not be in the future!";
                lblDateOfBirthMessage.Visible = true;
                return;
            }

            int nGenderId = Convert.ToInt32(((DropDownList)gvrRow.FindControl("ddlGender")).SelectedValue);
            int nLanguageId = Convert.ToInt32(((DropDownList)gvrRow.FindControl("ddlLanguage")).SelectedValue);
            int nUserTypeId = Convert.ToInt32(((DropDownList)gvrRow.FindControl("ddlUserType")).SelectedValue);
            string sPhoneNumber = (((TextBox)gvrRow.FindControl("tbPhoneNumber")).Text).Trim();

            EditClientViewModel UpdatedClient = new EditClientViewModel
            {
                nClientId = nUserId,
                sClientName = sClientName,
                sClientUserName = sClientUserName,
                dtDateOfBirth = dtDateOfBirth,
                nGenderId = nGenderId,
                nLanguageId = nLanguageId,
                nUserTypeId = nUserTypeId,
                sPhoneNumber = sPhoneNumber
            };

            getData.bUpdateUser(UpdatedClient);

            gvUserData.EditIndex = -1;
            string sSortedColumn = ViewState["SortColumn"] as string;
            string sOrderBy = ViewState["SortOrder"] as string;


            if (!string.IsNullOrEmpty(sSortedColumn) && !string.IsNullOrEmpty(sOrderBy))
            {
                List<ClientDto> updatedSortedClients = getData.SortClientColumn(sSortedColumn, sOrderBy);
                ViewState["SortedClients"] = updatedSortedClients;
                gvUserData.DataSource = updatedSortedClients;
            }

            else
            {
                int nCurrentUserId = Convert.ToInt32(Session["UserId"]);
                List<ClientDto> loUsers = getData.GetAllUsersExceptCurrent(nCurrentUserId);
                gvUserData.DataSource = loUsers;
            }

            gvUserData.DataBind();


        }
        #endregion
        #region
        /// <summary>
        /// Handles the GridView RowDeleting event to delete a user.
        /// </summary>
        /// <param name="sender">  The source of the event (DeleteButton). </param>
        /// <param name="e"> Provides data for deleting user </param>
        /// 


        protected void btnDelete_Click1(object sender, EventArgs e)
        {
            //ImageServiceProxy.ImageWebService imageWebService = new ImageServiceProxy.ImageWebService();

            string sImageWebServiceURL = ConfigurationManager.AppSettings["ImageWebServiceUrl"];
            UploadImageWS ImageWebService = new UploadImageWS();
            ImageWebService.Url = sImageWebServiceURL;

            if (ViewState["SortedClients"] != null)
            {
                List<ClientDto> sortedClients = (List<ClientDto>)ViewState["SortedClients"];
                gvUserData.DataSource = sortedClients;
                gvUserData.DataBind();

            }

            if (!string.IsNullOrEmpty(hdnSelectedClientId.Value))
            {
                int nClientId = Convert.ToInt32(hdnSelectedClientId.Value);
                ClientDto client = new GetData().oGetUserDetails(nClientId);

                GetData getData = new GetData();

                ImageWebService.sDeleteImage(client.sImage);
                getData.bDeleteUser(nClientId);


                int nCurrentUserId = Convert.ToInt32(Session["UserId"]);
                vLoadUsers(nCurrentUserId);

            }
        }


        #endregion

        #region
        /// <summary>
        /// moving the data of the grid view between indexes pages using pagination
        /// </summary>
        /// <param name="sender">The source of the event (GridView).</param>
        /// <param name="e"> provieds data for view indexes pages in grid view  </param>
        protected void vUserDataPageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvUserData.PageIndex = e.NewPageIndex;
            GetData getData = new GetData();
            int nCurrentUserId = Convert.ToInt32(Session["UserId"]);
            List<ClientDto> loUsers = getData.GetAllUsersExceptCurrent(nCurrentUserId);

            if (ViewState["SortedClients"] != null)
            {
                List<ClientDto> sortedClients = (List<ClientDto>)ViewState["SortedClients"];
                gvUserData.DataSource = sortedClients;
                gvUserData.DataBind();

            }
            else if (ViewState["SortColumn"] != null && ViewState["SortOrder"] != null)
            {
                string sSortedColumn = ViewState["SortColumn"].ToString();
                string sOrderBy = ViewState["SortOrder"].ToString();


                List<ClientDto> Clients = getData.SortClientColumn(sSortedColumn, sOrderBy);

                gvUserData.DataSource = Clients;
                gvUserData.DataBind();

            }
            else if (!string.IsNullOrEmpty(ddlGender.SelectedValue))
            {
                string sUserName = tbSearchUserName.Text;
                int? nGenderId = null;

                nGenderId = Convert.ToInt32(ddlGender.SelectedValue);
                List<ClientDto> SearchResult = getData.sNewSearchEngine(sUserName, nGenderId);

                gvUserData.DataSource = SearchResult;
                gvUserData.DataBind();

            }
            else
            {
                if (loUsers != null)
                {
                    gvUserData.DataSource = loUsers;
                    gvUserData.DataBind();
                }
                else
                {
                    gvUserData.DataSource = null;
                    gvUserData.DataBind();
                }
            }

        }
        #endregion
        #region
        /// <summary>
        /// encrypted the value from the query string 
        /// </summary>
        /// <param name="sPlainText"> the query string that wanted to encrypt </param>
        /// <returns> the query string encrypted </returns>
        public static string sEncryptValue(string sPlainText)
        {
            var sEncodeText = HttpServerUtility.UrlTokenEncode(Encoding.UTF8.GetBytes(sPlainText));

            return EncryptionHelper.sEncryptQueryString(sEncodeText);
        }
        #endregion
        #region
        /// <summary>
        /// this method for translating gender from data 
        /// </summary>
        /// <param name="genderValue"> the gender value </param>
        /// <returns> the reanslated one </returns>
        /// 
        protected string sTranslateGender(object oGenderValue)
        {
            if (oGenderValue == null) return string.Empty;

            string gender = oGenderValue.ToString().Trim();

            if (gender.Equals("Male", StringComparison.OrdinalIgnoreCase))
            {
                return GetGlobalResourceObject("ClientPreview", "lblClientGenderMale").ToString();

            }

            else if (gender.Equals("Female", StringComparison.OrdinalIgnoreCase))
            {
                return GetGlobalResourceObject("ClientPreview", "lblClientGenderFemale").ToString();

            }
            return gender; // fallback if something unexpected comes
        }
        #endregion
        #region
        /// <summary>
        /// translate language from database to arabic
        /// </summary>
        /// <param name="oLanguageValue"> the language value </param>
        /// <returns>the tanslated gender </returns>
        protected string sTranslateLanguage(object oLanguageValue)
        {
            if (oLanguageValue == null) return string.Empty;

            string sLanguage = oLanguageValue.ToString().Trim();

            if (sLanguage.Equals("Arabic", StringComparison.OrdinalIgnoreCase))
            {
                return GetGlobalResourceObject("ClientPreview", "lblClientLanguageArabic").ToString();

            }

            else if (sLanguage.Equals("English", StringComparison.OrdinalIgnoreCase))
            {
                return GetGlobalResourceObject("ClientPreview", "lblClientLanguageEnglish").ToString();

            } 
            else if(sLanguage.Equals("Math", StringComparison.OrdinalIgnoreCase))
            {
                return GetGlobalResourceObject("ClientPreview", "lblClientLanguageMath").ToString();

            }
            return sLanguage; // fallback if something unexpected comes
        }
        #endregion
        #region
        /// <summary>
        /// translate user types from the database
        /// </summary>
        /// <param name="oUserTypeValue"> the userType name </param>
        /// <returns> the translated userType</returns>
        protected string sTranslateUserType(object oUserTypeValue)
        {
            if (oUserTypeValue == null) return string.Empty;

            string sUserType = oUserTypeValue.ToString().Trim();

            if (sUserType.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                return GetGlobalResourceObject("ClientPreview", "lblClientUserTypeAdmin").ToString();

            }

            else if (sUserType.Equals("Student", StringComparison.OrdinalIgnoreCase))
            {
                return GetGlobalResourceObject("ClientPreview", "lblClientUserTypeStudent").ToString();

            }
            else if (sUserType.Equals("Teacher", StringComparison.OrdinalIgnoreCase))
            {
                return GetGlobalResourceObject("ClientPreview", "lblClientUserTypeTeacher").ToString();

            }
            return sUserType; // fallback if something unexpected comes
        }
        #endregion
        #region
        /// <summary>
        /// navigating between pages spacify on command name 
        /// </summary>
        /// <param name="sender">The source of the event (GridView).</param>
        /// <param name="e"> Contains the command name and argument ClientId from the GridView. </param>
        protected void gvUserData_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "EditPage" || e.CommandName == "ClientPreview")
            {
                if (e.CommandArgument == null) return;


                int clientId = Convert.ToInt32(e.CommandArgument);
                if (e.CommandName == "EditPage")
                {
                    string sUrl = "/NewPages/AddClientForm.aspx?" + sEncryptValue($"mode=edit&ClientId={clientId}");
                    Response.Redirect(sUrl);
                }
                else if (e.CommandName == "ClientPreview")
                {
                    string sUrl = "/NewPages/ClientPerviewPage.aspx?" + sEncryptValue($"ClientId={clientId}");
                    Response.Redirect(sUrl);
                }
            }
        }

        #endregion
        #region
        /// <summary>
        /// event when user click on add button it wil lnavigate to the add client page 
        /// </summary>
        /// <param name="sender"> The source of the event (addButton). </param>
        /// <param name="e"></param>
        protected void lbtnAddClientForm_Click(object sender, EventArgs e)
        {
            string sUrl = "/NewPages/AddClientForm.aspx?" + sEncryptValue($"mode=add");
            Response.Redirect(sUrl);
        }
        #endregion

      
    }
}

