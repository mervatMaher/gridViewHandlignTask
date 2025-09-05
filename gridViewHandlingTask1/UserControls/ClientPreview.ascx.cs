using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using gridViewHandlingTask.Dtos;
using gridViewHandlingTask.HelperMethods;

namespace gridViewHandlingTask.UserControls
{
    public partial class ClientPreview : System.Web.UI.UserControl
    {

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
              
            }
        }

        #region 
        /// <summary>
        /// Get the Client Data to show in a custom user control 
        /// </summary>
        /// <param name="nClientId"> recieve the client Id to get all the wanted data  </param>
        public void vGetClientDataPreview(int nClientId)
        {
            GetData getData = new GetData();
            //ImageWebService imageWebService = new ImageWebService();

            string sImageWebServiceURL = ConfigurationManager.AppSettings["ImageWebServiceUrl"];
            UploadImageWS ImageWebService = new UploadImageWS();
            ImageWebService.Url = sImageWebServiceURL;


            if (nClientId > 0)
            {
                ClientDto oClientData = getData.oGetUserDetails(nClientId);
                if (oClientData != null)
                {
                    lblCpClientName.Text = oClientData.sClientName;

                    lblCpClientUserName.Text = oClientData.sClientUserName;
                    lblClientDateOfBirth.Text = oClientData.dtDateOfBirth.ToString("yyyy-MM-dd");
                    lblClientPhoneNumber.Text = oClientData.sPhoneNumber;

                    if(oClientData.sGenderDescription == "Male")
                    {
                        string sMale = GetGlobalResourceObject("ClientPreview", "lblClientGenderMale").ToString();
                        lblClientGender.Text = sMale;
                    } else 
                    {
                        string sFemale = GetGlobalResourceObject("ClientPreview", "lblClientGenderFemale").ToString();
                        lblClientGender.Text = sFemale;
                    }
                    
                    if(oClientData.sUserTypeDescription == "Admin")
                    {
                        string sAdmin = GetGlobalResourceObject("ClientPreview", "lblClientUserTypeAdmin").ToString();
                        lblClientType.Text = sAdmin;

                    } else if (oClientData.sUserTypeDescription == "Student")
                    {
                        string sStudent = GetGlobalResourceObject("ClientPreview", "lblClientUserTypeStudent").ToString();
                        lblClientType.Text = sStudent;
                    } else
                    {
                        string sTeacher = GetGlobalResourceObject("ClientPreview", "lblClientUserTypeTeacher").ToString();
                        lblClientType.Text = sTeacher;
                    }


                    if(oClientData.sLanguageDescription == "Arabic")
                    {
                        string sArabic = GetGlobalResourceObject("ClientPreview", "lblClientLanguageArabic").ToString();
                        lblClientLanguage.Text = sArabic;
                    } else if (oClientData.sLanguageDescription == "English")
                    {
                        string sEnglish = GetGlobalResourceObject("ClientPreview", "lblClientLanguageEnglish").ToString();
                        lblClientLanguage.Text = sEnglish;
                    } else
                    {
                        string sMath = GetGlobalResourceObject("ClientPreview", "lblClientLanguageMath").ToString();
                        lblClientLanguage.Text = sMath;
                    }


                    if (!string.IsNullOrEmpty(oClientData.sImage))
                    {

                        string sResultImage = ImageWebService.sGetImage(oClientData.sImage);
                        if (!string.IsNullOrEmpty(sResultImage))
                        {
                            imgUserImagePreview.ImageUrl = sResultImage;
                            imgUserImagePreview.Style["display"] = "block";

                            btnUpdateImage.Visible = true;
                            btnDeleteImage.Visible = true;

                        }
                        else
                        {
                            imgUserImagePreview.ImageUrl = string.Empty;
                            imgUserImagePreview.Style["display"] = "none";
                            btnDeleteImage.Visible = false;

                        } 
                    }
                    else
                    {
                        imgUserImagePreview.ImageUrl = string.Empty;
                        imgUserImagePreview.Style["display"] = "none";
                        btnDeleteImage.Visible = false;
                    }
     
                }
                else
                {
                    lblNoUserMessage.Text = "there is no user with this id";
                    lblNoUserMessage.Visible = true;
                }

                int nCurrentUserId = Convert.ToInt32(Session["UserId"]);
                var CurrentUser = getData.oGetUserDetails(nCurrentUserId);

                if (CurrentUser.sUserTypeDescription == "Admin")
                {
                    btnBack.Visible = true;
                    btnUpdateImage.Visible = false;
                    btnDeleteImage.Visible = false;
                    fuUploadImage.Visible = false;

                }

                else
                {
                    btnBack.Visible = false;
                    btnUpdateImage.Visible = true;
                    //btnDeleteImage.Visible = true;
                    fuUploadImage.Visible = true;
                }
            }
              
        }
        #endregion

        public void vUpdateUserImage(object sender, EventArgs e)
        {
            lblMessageNoImage.Visible = false;
            GetData getData = new GetData();
            int nClientId = Convert.ToInt32(Session["UserId"]);

            string sImageWebServiceURL = ConfigurationManager.AppSettings["ImageWebServiceUrl"];
            UploadImageWS ImageWebService = new UploadImageWS();
            ImageWebService.Url = sImageWebServiceURL;

            try
            {
                if (fuUploadImage.HasFile)
                {
                    byte[] bImageBytes = fuUploadImage.FileBytes;

                    var sFileExtension = Path.GetExtension(fuUploadImage.FileName);
                    var sFileName = $"Client_{nClientId}{sFileExtension}";


                    string sResultImage = ImageWebService.sUploadImage(bImageBytes, sFileName);


                    imgUserImagePreview.ImageUrl = sResultImage;
                    imgUserImagePreview.Style["display"] = "block";

                    var result = getData.sUpdateUserImage(nClientId, sFileName);

                    if (result == null)
                    {
                        imgUserImagePreview.Style["display"] = "none";
                        imgUserImagePreview.ImageUrl = string.Empty;
                    }

                    vGetClientDataPreview(nClientId);

                }
                else
                {
                    lblMessageNoImage.Text = "At least Select One Image to Upload!";
                    lblMessageNoImage.Visible = true;
                    btnDeleteImage.Visible = false;
                }

                
            }

            catch (Exception ex)
            {
                lblNoUserMessage.Text = " Error updating image: " + ex.Message;
                lblNoUserMessage.Visible = true;
            }
            
        }

        public void vDeleteUserImage(object sender, EventArgs e)
        {
            GetData getData = new GetData();
            string sImageWebServiceURL = ConfigurationManager.AppSettings["ImageWebServiceUrl"];
            UploadImageWS ImageWebService = new UploadImageWS();
            ImageWebService.Url = sImageWebServiceURL;


            int nClientId = Convert.ToInt32(Session["UserId"]);

            var userDetails = getData.oGetUserDetails(nClientId);
            if (!string.IsNullOrEmpty(userDetails.sImage))
            {
                getData.vDeleteImageFromUser(nClientId);
                ImageWebService.sDeleteImage(userDetails.sImage);
               
            }

            imgUserImagePreview.ImageUrl = string.Empty;
   
            imgUserImagePreview.Style["display"] = "none";

            btnDeleteImage.Visible = false;


            vGetClientDataPreview(nClientId);

        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect($"~/NewPages/UserDetails.aspx");
        }

       
    }
}