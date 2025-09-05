using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using gridViewHandlingTask.Dtos;
using gridViewHandlingTask.HelperMethods;
using gridViewHandlingTask.ViewModel;


namespace gridViewHandlingTask.NewPages
{
    public partial class AddClientForm : System.Web.UI.Page
    {
        #region
        /// <summary>
        /// Initializes the page and sets the visibility of buttons based on the "mode" query string parameter.
        /// Also loads gender, language, and user type data, and fetches user data for editing if needed        
        /// </summary>
        /// <param name="sender"> The source of the event (the page). </param>
        /// <param name="e"> Event data associated with the page load event. </param>
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                tbAddDateOfBirthForUser.Attributes["max"] = DateTime.Now.ToString("yyyy-MM-dd");

                var sQuery = Request.QueryString.ToString();

                var bArrDecrypted = HttpServerUtility.UrlTokenDecode(EncryptionHelper.sDecryptQueryString(sQuery));
                var sDecryptedString = Encoding.UTF8.GetString(bArrDecrypted);

                NameValueCollection Parsed = HttpUtility.ParseQueryString(sDecryptedString);

                Dictionary<string, string> dKeyValues = new Dictionary<string, string>();
                foreach (string sKey in Parsed.AllKeys)
                {
                    dKeyValues[sKey] = Parsed[sKey];
                }

                string sMode = dKeyValues.ContainsKey("mode") ? dKeyValues["mode"] : null;

                if (sMode == "add")
                {
                    btnAddUserButton.Visible = true;
                    btnUpdateUser.Visible = false;
    
                }
                else if (sMode == "edit")
                {
                    btnAddUserButton.Visible = false;
                    btnUpdateUser.Visible = true;
            
                    phPassword.Controls.Clear();

                }
                vLoadGenders();
                vLoadLanguages();
                vLoadUserTypes();

                var sIdStr = dKeyValues.ContainsKey("ClientId") ? dKeyValues["ClientId"] : null;

                if (!string.IsNullOrEmpty(sIdStr))
                {
                    int nClientId = Convert.ToInt32(sIdStr);

                    vGetDataClientForUpdate(nClientId);
                }


            }
        }
        #endregion
        #region
        /// <summary>
        /// submits the new client data to the database when the "Add User" button is clicked.
        /// Validates the date of birth, builds a client object, and redirects to userDetails page upon success.
        /// </summary>
        /// <param name="sender"> The source of the event (the Add button). </param>
        /// <param name="e"> Event data for the click event.</param>
        protected void vAddNewClient(object sender, EventArgs e)
        { 
            GetData getData = new GetData();

            int nCurrentUserId = Convert.ToInt32(Session["UserId"]);
            var nCurrentUserData = getData.oGetUserDetails(nCurrentUserId);
            string sCurrentUserType = nCurrentUserData.sUserTypeDescription;
            string sAddNameTextBox = (tbAddNewNameForUser.Text).Trim();
            string sAddUserNameTextBox = (tbAddUserNameForUser.Text).Trim();

            //tbAddUserNameForUser.Text;
            int? sCurrentIdUserInRow = null;
            bool bNameExist = getData.bCheckIfUserNameExists(sAddUserNameTextBox, sCurrentIdUserInRow);
            if (bNameExist)
            {

                lblMessageExistUserName.Text = GetGlobalResourceObject("AddClientForm", "lblExistUser").ToString();
                lblMessageExistUserName.Visible = true;
                return;
            }
 
            DateTime dtAddDateOfBirth = Convert.ToDateTime(tbAddDateOfBirthForUser.Text);
            
            if (dtAddDateOfBirth > DateTime.Now)
            {
                lblMessageNewDateOfBirth.Text = GetGlobalResourceObject("AddClientForm", "lblMessageFutureDate").ToString();
                lblMessageNewDateOfBirth.Visible = true;
                return;
            }
            string sPasswordForUser = tbNewPassword.Text;
            int ngenderId = Convert.ToInt32(ddlAddGenderForUser.SelectedValue);
            int nLanguageId = Convert.ToInt32(ddlAddLanguageForUser.SelectedValue);
            int nUserTypeId = Convert.ToInt32(ddlAddUserTypeForUser.SelectedValue);
            string sPhoneNumber = tbNewPhoneNumber.Text;

            AddClientViewModel addNewClient = new AddClientViewModel
            {
                sClientName = sAddNameTextBox,
                sClientUserName = sAddUserNameTextBox,
                dtDateOfBirth = dtAddDateOfBirth,
                sPassword = sPasswordForUser,
                nGenderId = ngenderId,
                nLanguageId = nLanguageId,
                nUserTypeId = nUserTypeId,
                sPhoneNumber = sPhoneNumber
            };

            if (fuUploadImage.HasFile)
            {
                byte[] bArrFileUploadImage = fuUploadImage.FileBytes;

                string sImageWebServiceURL = ConfigurationManager.AppSettings["ImageWebServiceUrl"];
                UploadImageWS ImageWebService = new UploadImageWS();
                ImageWebService.Url = sImageWebServiceURL;

                string sFileExtension = Path.GetExtension(fuUploadImage.FileName);
                string sFileName = $"{Guid.NewGuid()}{sFileExtension}";


                //var sFileName = fuUploadImage.FileName;

                var result = ImageWebService.sUploadImage(bArrFileUploadImage, sFileName);

                addNewClient.sImage = sFileName;

                imgUserImage.ImageUrl = result;

                imgUserImage.Style["display"] = "block";
                imgUserImage.Style["width"] = "100px";
                imgUserImage.Style["height"] = "100px";
            }
                getData.bAddUser(addNewClient);

            Response.Redirect("UserDetails.aspx");
            
        }
        #endregion
        #region
        /// <summary>
        /// Retrieves client data for updating when the page is loaded in edit mode.
        /// </summary>
        /// <param name="nClientId">the Specific ClientId that we want to update his data </param>
        protected void vGetDataClientForUpdate(int nClientId)
        {
            GetData getData = new GetData();

            string sImageWebServiceURL = ConfigurationManager.AppSettings["ImageWebServiceUrl"];
            UploadImageWS ImageWebService = new UploadImageWS();
            ImageWebService.Url = sImageWebServiceURL;

            ClientDto oClient = getData.oGetUserDetails(nClientId);
            if (oClient != null)
            {
                tbAddNewNameForUser.Text = oClient.sClientName;
                tbAddUserNameForUser.Text = oClient.sClientUserName;
                tbAddDateOfBirthForUser.Text = (oClient.dtDateOfBirth).ToString("yyyy-MM-dd");
                ddlAddGenderForUser.SelectedValue = (oClient.nGenderId).ToString();
                ddlAddLanguageForUser.SelectedValue = (oClient.nLanguageId).ToString();     
                ddlAddUserTypeForUser.SelectedValue = (oClient.nUserTypeId).ToString();
                tbNewPhoneNumber.Text = oClient.sPhoneNumber;

                if (!string.IsNullOrWhiteSpace(oClient.sImage))
                {

                    string sMainPathImage = ImageWebService.sGetImage(oClient.sImage);

                    if (!string.IsNullOrEmpty(sMainPathImage))
                    {
                        imgUserImage.ImageUrl = sMainPathImage;
                        imgUserImage.Style["display"] = "block";
                    }
                    else
                    {
                        imgUserImage.ImageUrl = string.Empty;
                        imgUserImage.Style["display"] = "none";
                    }
                }
                else
                {
                    imgUserImage.ImageUrl = string.Empty;
                    imgUserImage.Style["display"] = "none";
                }

         
            } 
        }

        #endregion
        #region
        /// <summary>
        /// Handles the update of client data when the "Update User" button is clicked.
        /// </summary> 
        /// <param name="sender"> The source of the event (the Add button).</param>
        /// <param name="e">  Event data for the click event. </param>
        protected void vUpdateClient(object sender, EventArgs e)
        {
           
            GetData getData = new GetData();
            string sImageWebServiceURL = ConfigurationManager.AppSettings["ImageWebServiceUrl"];
            UploadImageWS ImageWebService = new UploadImageWS();
            ImageWebService.Url = sImageWebServiceURL;

            var sQuery = Request.QueryString.ToString();

            byte[] bArrDecrypted = HttpServerUtility.UrlTokenDecode(EncryptionHelper.sDecryptQueryString(sQuery));
            string sDecryptedString = Encoding.UTF8.GetString(bArrDecrypted);

            NameValueCollection Parsed = HttpUtility.ParseQueryString(sDecryptedString);

            Dictionary<string, string> dKeyValues = new Dictionary<string, string>();
            foreach (string sKey in Parsed.AllKeys)
            {
                dKeyValues[sKey] = Parsed[sKey];
            }

            var sClientId = dKeyValues.ContainsKey("ClientId") ? dKeyValues["ClientId"] : null;
            
            int nClientId = Convert.ToInt32(sClientId);

            string sAddNameTextBox = (tbAddNewNameForUser.Text).Trim();
            string sAddUserNameTextBox = (tbAddUserNameForUser.Text).Trim();
            bool bCheckUserExist = getData.bCheckIfUserNameExists(sAddUserNameTextBox, nClientId);

            if(bCheckUserExist)
            {
                lblMessageExistUserName.Text = "User Name already exists, please choose another one!!";
                lblMessageExistUserName.Visible = true;
                return;
            }
            DateTime dtAddDateOfBirth = Convert.ToDateTime(tbAddDateOfBirthForUser.Text);

            if (dtAddDateOfBirth > DateTime.Now)
            {
                lblMessageNewDateOfBirth.Text = "the date of Birth must not be in the future!!";
                lblMessageNewDateOfBirth.Visible = true;
                return;
            }

            lblMessageNewDateOfBirth.Text = "";
            lblMessageNewDateOfBirth.Visible = false;
            int nGenderId = Convert.ToInt32(ddlAddGenderForUser.SelectedValue);
            int nLanguageId = Convert.ToInt32(ddlAddLanguageForUser.SelectedValue);
            int nUserTypeId = Convert.ToInt32(ddlAddUserTypeForUser.SelectedValue);
            string sPhoneNumber = tbNewPhoneNumber.Text;
          

            EditClientViewWithImage editView = new EditClientViewWithImage()
            {
                nClientId = nClientId,
                sClientName = sAddNameTextBox,
                sClientUserName = sAddUserNameTextBox,
                dtDateOfBirth = dtAddDateOfBirth,
                nGenderId = nGenderId,
                nLanguageId = nLanguageId,
                nUserTypeId = nUserTypeId,
                sPhoneNumber = sPhoneNumber
            };

            if (fuUploadImage.HasFile)
            {
                byte[] bytesFileUploadImage = fuUploadImage.FileBytes;

                string sFileExtension = Path.GetExtension(fuUploadImage.FileName);
                string sFileName = $"{Guid.NewGuid()}{sFileExtension}";
                //string sFileName = $"Client_{nClientId}{sFileExtension}";


                var result = ImageWebService.sUploadImage(bytesFileUploadImage, sFileName);

                editView.sImage = sFileName;


                imgUserImage.ImageUrl = result;
                imgUserImage.Style["display"] = "block";
                imgUserImage.Style["width"] = "100px";
                imgUserImage.Style["height"] = "100px";

            }

            getData.bUpdateUserWithImage(editView);

            getData.oGetUserDetails(nClientId);
            Response.Redirect("UserDetails.aspx");

        }
        #endregion
        #region
        /// <summary>
        /// Load the genders that in the database to the dropdown list for adding a new user or update existing user.
        /// </summary>
        public void vLoadGenders()
        {
            GetData getData = new GetData();
      
                ddlAddGenderForUser.DataSource = getData.GetGenderlist();
                ddlAddGenderForUser.DataTextField = "sGenderDescription";
                ddlAddGenderForUser.DataValueField = "nGenderId";
                ddlAddGenderForUser.DataBind();

            DropDownList ddlGender = ddlAddGenderForUser;

            foreach (ListItem item in ddlGender.Items)
            {
                if (string.IsNullOrWhiteSpace(item.Value)) continue;
                 if(item.Text == "Male") 
                    item.Text = GetGlobalResourceObject("ClientPreview", "lblClientGenderMale").ToString();

                else if (item.Text == "Female")
                    item.Text = GetGlobalResourceObject("ClientPreview", "lblClientGenderFemale").ToString();
            }


            string selectText = GetGlobalResourceObject("UserDetails", "SelectedList").ToString();
            ddlAddGenderForUser.Items.Insert(0, new ListItem(selectText, ""));
                ddlAddGenderForUser.SelectedIndex = 0;  
            

        }
        #endregion
        #region
        /// <summary>
        /// Loads the languages from the database into the dropdown list for adding a new user or updating an existing user.
        /// </summary>
        public void vLoadLanguages ()
        {
            GetData getData = new GetData();
         
                ddlAddLanguageForUser.DataSource = getData.GetLanguageList();
                ddlAddLanguageForUser.DataTextField = "sLanguageDescription";
                ddlAddLanguageForUser.DataValueField = "nLanguageId";
                ddlAddLanguageForUser.DataBind();


            DropDownList ddlLanguae = ddlAddLanguageForUser;

            foreach (ListItem item in ddlLanguae.Items)
            {
                if (string.IsNullOrWhiteSpace(item.Value)) continue;

                if (item.Text == "Arabic")
                    item.Text = GetGlobalResourceObject("ClientPreview", "lblClientLanguageArabic").ToString();

                else if (item.Text == "English")
                    item.Text = GetGlobalResourceObject("ClientPreview", "lblClientLanguageEnglish").ToString();

                else if (item.Text == "Math")
                    item.Text = GetGlobalResourceObject("ClientPreview", "lblClientLanguageMath").ToString();
            }


            string selectText = GetGlobalResourceObject("UserDetails", "SelectedList").ToString();

            ddlAddLanguageForUser.Items.Insert(0, new ListItem(selectText, ""));
                ddlAddLanguageForUser.SelectedIndex = 0;
        }
        #endregion
        #region
        /// <summary>
        /// Loads user types from the database into the dropdown list for adding a new user or updating an existing user.
        /// </summary>
        public void vLoadUserTypes()
        {
            GetData getData = new GetData();
            int nCurrentUserId = Convert.ToInt32(Session["UserId"]);
            ClientDto CurrentUserData = getData.oGetUserDetails(nCurrentUserId);

            string sCurrentUserType = CurrentUserData.sUserTypeDescription;

                ddlAddUserTypeForUser.DataSource = getData.GetUserTypeListExceptAdmins(sCurrentUserType);
                ddlAddUserTypeForUser.DataTextField = "sUserTypeDescription";
                ddlAddUserTypeForUser.DataValueField = "nUserTypeId";
                ddlAddUserTypeForUser.DataBind();


            DropDownList ddlUserType = ddlAddUserTypeForUser;

            foreach (ListItem item in ddlUserType.Items)
            {
                if (string.IsNullOrWhiteSpace(item.Value)) continue;

                if (item.Text == "Admin")
                    item.Text = GetGlobalResourceObject("ClientPreview", "lblClientUserTypeAdmin").ToString();

                else if (item.Text == "Student")
                    item.Text = GetGlobalResourceObject("ClientPreview", "lblClientUserTypeStudent").ToString();

                else if (item.Text == "Teacher")
                    item.Text = GetGlobalResourceObject("ClientPreview", "lblClientUserTypeTeacher").ToString();
            }

            string selectText = GetGlobalResourceObject("UserDetails", "SelectedList").ToString();

            ddlAddUserTypeForUser.Items.Insert(0, new ListItem(selectText, ""));
                ddlAddUserTypeForUser.SelectedIndex = 0;
        }
        #endregion


        #region
            /// <summary>
            ///  Go Back Method to ge to the previous
            /// </summary>
            /// <param name="sender"></param>
            /// <param name="e"></param>

        protected void vGoBack(object sender, EventArgs e)
        {
            Response.Redirect($"~/NewPages/UserDetails.aspx");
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
            else if (sLanguage.Equals("Math", StringComparison.OrdinalIgnoreCase))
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
       
    }
}

