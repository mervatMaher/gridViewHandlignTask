using gridViewHandlingTask.DataAccessLayer;
using gridViewHandlingTask.Dtos;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using gridViewHandlingTask.ViewModel;

namespace gridViewHandlingTask.HelperMethods
{
    public class GetData
    {
        #region
        /// <summary>
        ///   Searches for specific users by their username, gender, or both.
        /// </summary>
        /// <param name="sClientUserName">The username or part of it to search for.</param>
        /// <param name="nGenderId"> The specific gender ID to filter by (optional).</param>
        /// <returns>A list of users matching the given username and/or gender.</returns>
        public List<ClientDto> sNewSearchEngine(string sClientUserName, int? nGenderId)
        {
            DataAccess dataAccess = new DataAccess();
            string sQuery = "NewSearchQuery";
            SqlParameter[] spArrParameters = new SqlParameter[]
            {
                new SqlParameter("@ClientUserName", sClientUserName),
                new SqlParameter ("@GenderId", nGenderId)
            };
            var dtResult = dataAccess.dtExecuteSelectWithParams(sQuery, CommandType.StoredProcedure, spArrParameters);
            List<ClientDto> loClients = new List<ClientDto>();

            if (dtResult.Rows.Count == 0)
            {
                return null;
            }

            foreach (DataRow drDataRow in dtResult.Rows)
            {
                loClients.Add(new ClientDto
                {
                    nClientId = Convert.ToInt32(drDataRow["ClientId"]),
                    sClientName = drDataRow["ClientName"].ToString(),
                    sClientUserName = drDataRow["ClientUserName"].ToString(),
                    dtDateOfBirth = Convert.ToDateTime(drDataRow["DateOfBirth"]),
                    nGenderId = Convert.ToInt32(drDataRow["GenderId"]),
                    nLanguageId = Convert.ToInt32(drDataRow["LanguageId"]),
                    nUserTypeId = Convert.ToInt32(drDataRow["UserTypeId"]),
                    sGenderDescription = drDataRow["GenderDescription"].ToString(),
                    sLanguageDescription = drDataRow["LanguageDescription"].ToString(),
                    sUserTypeDescription = drDataRow["UserTypeDescription"].ToString(),
                    sPhoneNumber = drDataRow["PhoneNumber"].ToString()
                });
            }
            return loClients;
        }
        #endregion
        #region
        /// <summary>
        /// Retrieves user details based on the provided user ID.
        /// </summary>
        /// <param name="nUsertId"> the specific userId to get the user data </param>
        /// <returns> object of the specific user that match the userId </returns>
        public ClientDto oGetUserDetails(int nUsertId)
        {
            DataAccess dataAccess = new DataAccess();
            string sQuery = "GetUserData";
            SqlParameter[] sqArrParameters = new SqlParameter[]
            {
                new SqlParameter("@UserId", nUsertId)
            };

            DataTable dtResult = dataAccess.dtExecuteSelectWithParams(sQuery, CommandType.StoredProcedure, sqArrParameters);
            if (dtResult.Rows.Count == 0)
            {
                return null;
            }

            ClientDto client = new ClientDto();

            foreach (DataRow drRow in dtResult.Rows)
            {
                client = new ClientDto
                {
                    nClientId = Convert.ToInt32(drRow["ClientId"]),
                    sClientName = drRow["ClientName"].ToString(),
                    sClientUserName = drRow["ClientUserName"].ToString(),
                    dtDateOfBirth = Convert.ToDateTime(drRow["DateOfBirth"]),
                    nGenderId = Convert.ToInt32(drRow["GenderId"]),
                    nLanguageId = Convert.ToInt32(drRow["LanguageId"]),
                    nUserTypeId = Convert.ToInt32(drRow["UserTypeId"]),
                    sGenderDescription = drRow["GenderDescription"].ToString(),
                    sLanguageDescription = drRow["LanguageDescription"].ToString(),
                    sUserTypeDescription = drRow["UserTypeDescription"].ToString(),
                    sPhoneNumber = drRow["PhoneNumber"].ToString(),
                    sImage = drRow["Image"] == DBNull.Value ? null : drRow["Image"].ToString()
                };
            }
            return client;
        }
        #endregion
        #region
        /// <summary>
        /// Get All the users in a list except the current user.
        /// </summary>
        /// <param name="nCurrentUserId"> the id of the current user</param>
        /// <returns> List ob object to get all users except current</returns>
        public List<ClientDto> GetAllUsersExceptCurrent(int nCurrentUserId)
        {
            DataAccess dataAccess = new DataAccess();
            string sQuery = "GetAllUsersExceptCurrent";
            SqlParameter[] sqArrParameters = new SqlParameter[]
            {
                new SqlParameter("@CurrentUserId", nCurrentUserId)
            };
            DataTable dtResult = dataAccess.dtExecuteSelectWithParams(sQuery, CommandType.StoredProcedure, sqArrParameters);
            if (dtResult.Rows.Count == 0)
            {
                return null;
            }
            List<ClientDto> clients = new List<ClientDto>();

            foreach (DataRow drRow in dtResult.Rows)
            {
                clients.Add(new ClientDto
                {
                    nClientId = Convert.ToInt32(drRow["ClientId"]),
                    sClientName = drRow["ClientName"].ToString(),
                    sClientUserName = drRow["ClientUserName"].ToString(),
                    dtDateOfBirth = Convert.ToDateTime(drRow["DateOfBirth"]),
                    nGenderId = Convert.ToInt32(drRow["GenderId"]),
                    nLanguageId = Convert.ToInt32(drRow["LanguageId"]),
                    nUserTypeId = Convert.ToInt32(drRow["UserTypeId"]),
                    sGenderDescription = drRow["GenderDescription"].ToString(),
                    sLanguageDescription = drRow["LanguageDescription"].ToString(),
                    sUserTypeDescription = drRow["UserTypeDescription"].ToString(),
                    sPhoneNumber = drRow["PhoneNumber"].ToString()

                });
            }

            return clients;
        }
        #endregion
        #region 
        /// <summary>
        /// Get All THe gender list from the database.
        /// </summary>
        /// <returns> List of genders </returns>
        public List<GenderDto> GetGenderlist()
        {
            DataAccess dataAccess = new DataAccess();
            var sQery = " Select * " +
                " From Gender  ";


            DataTable dtResult = dataAccess.dtExecuteSelectWithoutParameter(sQery, CommandType.Text);
            if (dtResult.Rows.Count == 0)
            {
                return null;
            }
            List<GenderDto> genderList = new List<GenderDto>();
            foreach (DataRow drRow in dtResult.Rows)
            {
                genderList.Add(new GenderDto
                {
                    nGenderId = Convert.ToInt32(drRow["GenderId"]),
                    sGenderDescription = drRow["GenderDescription"].ToString()
                });
            }

            return genderList;



        }
        #endregion
        #region
        /// <summary>
        /// Get All the languages from the database.
        /// </summary>
        /// <returns>List of all the language that in database </returns>
        public List<LanguageDto> GetLanguageList()
        {
            DataAccess dataAccess = new DataAccess();
            var sQuery = "Select * From Language ";

            DataTable dtResult = dataAccess.dtExecuteSelectWithoutParameter(sQuery, CommandType.Text);
            List<LanguageDto> languageList = new List<LanguageDto>();
            if (dtResult.Rows.Count == 0)
            {
                return languageList;
            }
            else
            {
                foreach (DataRow drRow in dtResult.Rows)
                {
                    languageList.Add(new LanguageDto
                    {
                        nLanguageId = Convert.ToInt32(drRow["LanguageId"]),
                        sLanguageDescription = drRow["LanguageDescription"].ToString()
                    });
                }

                return languageList;
            }


        }
        #endregion
        #region
        /// <summary>
        /// Get All the user types from the database.
        /// </summary>
        /// <returns> List of userTypes that in database. </returns>
        public List<UserTypeDto> GetUserTypeList()
        {
            DataAccess dataAccess = new DataAccess();
            string sQuery = "Select * From UserType ";
            DataTable dtResult = dataAccess.dtExecuteSelectWithoutParameter(sQuery, CommandType.Text);
            if (dtResult.Rows.Count == 0)
            {
                return null;
            }

            List<UserTypeDto> userTypeList = new List<UserTypeDto>();
            foreach (DataRow drRow in dtResult.Rows)
            {
                userTypeList.Add(new UserTypeDto
                {
                    nUserTypeId = Convert.ToInt32(drRow["UserTypeId"]),
                    sUserTypeDescription = drRow["UserTypeDescription"].ToString()
                });
            }
            return userTypeList;

        }
        #endregion
        #region
        /// <summary>
        /// Get All the user types from the database except the admin user type.
        /// </summary>
        /// <param name="sUserTypeAdmin"> The description of the admin user type to exclude from the results. </param>
        /// <returns> A list of user types excluding the specified admin type; null if none found </returns>
        public List<UserTypeDto> GetUserTypeListExceptAdmins(string sUserTypeAdmin)
        {
            DataAccess dataAccess = new DataAccess();
            string sQuery = "Select * From UserType " +
                "Where UserTypeDescription <> @userTypeAdmin";

            SqlParameter[] sqArrParameters = new SqlParameter[] {
            new SqlParameter ("@userTypeAdmin", sUserTypeAdmin)
            };
            DataTable dtResult = dataAccess.dtExecuteSelectWithParams(sQuery, CommandType.Text, sqArrParameters);
            if (dtResult.Rows.Count == 0)
            {
                return null;
            }

            List<UserTypeDto> userTypeList = new List<UserTypeDto>();
            foreach (DataRow dtRow in dtResult.Rows)
            {
                userTypeList.Add(new UserTypeDto
                {
                    nUserTypeId = Convert.ToInt32(dtRow["UserTypeId"]),
                    sUserTypeDescription = dtRow["UserTypeDescription"].ToString()
                });
            }
            return userTypeList;

        }
        #endregion
        #region
        /// <summary>
        /// Adds a new user to the database using the object contains the wanted user data.
        /// </summary>
        /// <param name="addClientView"> object having the wanted user data to add </param>
        /// <returns> true if the user go added , false otherwise. </returns>
        public bool bAddUser(AddClientViewModel addClientView)
        {
            DataAccess dataAccess = new DataAccess();
            string sQuery = "AddNewUser";
            SqlParameter[] sqArrParameters = new SqlParameter[]
            {
                new SqlParameter ("@ClientName", addClientView.sClientName),
                new SqlParameter ("@ClientUserName", addClientView.sClientUserName),
                new SqlParameter ("@DateOfBirth", addClientView.dtDateOfBirth),
                new SqlParameter ("@Password", addClientView.sPassword),
                new SqlParameter ("@GenderId", addClientView.nGenderId),
                new SqlParameter ("@LanguageId", addClientView.nLanguageId),
                new SqlParameter ("@UserTypeId", addClientView.nUserTypeId),
                new SqlParameter ("@PhoneNumber", addClientView.sPhoneNumber),
                new SqlParameter ("@Image", addClientView.sImage)
            };

            int nResult = dataAccess.nExecuteNonQueryWithParams(sQuery, CommandType.StoredProcedure, sqArrParameters);
            return nResult > 0;
        }
        #endregion
        #region
        /// <summary>
        /// Updates the user data in the database using the object contains the new user data.
        /// </summary>
        /// <param name="clientView">object having the updating user data to update</param>
        /// <returns>  true if the user go added , false otherwise. </returns>
        public bool bUpdateUser(EditClientViewModel clientView)
        {
            DataAccess dataAccess = new DataAccess();

            string sQuery = "UpdateUserData";
            SqlParameter[] spArrParameters = new SqlParameter[]
            {
                new SqlParameter("@ClientId", clientView.nClientId),
                new SqlParameter("@ClientName", clientView.sClientName),
                new SqlParameter("@ClientUserName", clientView.sClientUserName),
                new SqlParameter("@DateOfBirth", clientView.dtDateOfBirth),
                new SqlParameter("@GenderId", clientView.nGenderId),
                new SqlParameter("@LanguageId", clientView.nLanguageId),
                new SqlParameter("@UserTypeId", clientView.nUserTypeId),
                new SqlParameter("@PhoneNumber", clientView.sPhoneNumber)
            };
            int nResult = dataAccess.nExecuteNonQueryWithParams(sQuery, CommandType.StoredProcedure, spArrParameters);
            return nResult > 0;
        }
        #endregion
        #region
        /// <summary>
        /// Deletes a user from the database based on the provided client ID.
        /// </summary>
        /// <param name="nClientId"> the client id that will match the specific user to delete. </param>
        /// <returns> true if the got deleted , false otherwise. </returns>
        public bool bDeleteUser(int nClientId)
        {
            DataAccess dataAccess = new DataAccess();
            var query = "DeleteUser";
            SqlParameter[] spArrParameters = new SqlParameter[]
            {
                new SqlParameter("@ClientId", nClientId)
            };
            int nResult = dataAccess.nExecuteNonQueryWithParams(query, CommandType.StoredProcedure, spArrParameters);
            return nResult > 0;
        }
        #endregion
        #region
        /// <summary>
        /// Checks if a username already exists in the database.
        /// </summary>
        /// <param name="sUserName">the entered user name that we want to check if its exist or not</param>
        /// <returns> true if the user already exist , false otherwise </returns>
        public bool bCheckIfUserNameExists(string sUserName, int? nClientId)
        {
            DataAccess dataAccess = new DataAccess();
            string sQuery = "CheckIfUserNameExists";
            SqlParameter[] spArrParameters = new SqlParameter[]
            {
                new SqlParameter("@ClientUserName", sUserName),
                new SqlParameter ("@ClientId", nClientId)
            };
            int nResult = dataAccess.nExecuteScalarWithParams(sQuery, CommandType.StoredProcedure, spArrParameters);
            return nResult > 0;

        }
        #endregion

        #region
        /// <summary>
        /// sorting data with wanted column name and the order of sorting the data (ASC, DESC )
        /// </summary>
        /// <param name="sSortBy"> the column name to sort</param>
        /// <param name="sOrderBy"> the order way to sort the spacific column </param>
        /// <returns></returns>
        public List<ClientDto> SortClientColumn(string sSortBy, string sOrderBy )
        {
            DataAccess dataAccess = new DataAccess();
            string sQuery = "SortedClients";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter ("@SortBy", sSortBy),
                new SqlParameter ("@OrderBy", sOrderBy)
            };

            DataTable dtResult = dataAccess.dtExecuteSelectWithParams(sQuery, CommandType.StoredProcedure, parameters);
            if (dtResult.Rows.Count == 0)
            {
                return null;
            }
            List<ClientDto> clients = new List<ClientDto>();
            foreach(DataRow drRow in dtResult.Rows)
            {
                if(drRow["UserTypeDescription"].ToString() != "Admin")
                {
                    clients.Add(new ClientDto
                    {
                        nClientId = Convert.ToInt32(drRow["ClientId"]),
                        sClientName = drRow["ClientName"].ToString(),
                        sClientUserName = drRow["ClientUserName"].ToString(),
                        dtDateOfBirth = Convert.ToDateTime(drRow["DateOfBirth"]),
                        nGenderId = Convert.ToInt32(drRow["GenderId"]),
                        nLanguageId = Convert.ToInt32(drRow["LanguageId"]),
                        nUserTypeId = Convert.ToInt32(drRow["UserTypeId"]),
                        sGenderDescription = drRow["GenderDescription"].ToString(),
                        sLanguageDescription = drRow["LanguageDescription"].ToString(),
                        sUserTypeDescription = drRow["UserTypeDescription"].ToString(),
                        sPhoneNumber = drRow["PhoneNumber"].ToString(),
                    });
                }
              
            }
            return clients;
        }
        #endregion

        #region
        /// <summary>
        /// updating user with adding image
        /// </summary>
        /// <param name="clientView">the client object data that i will update it in the database </param>
        /// <returns> true if user got updated false if its not</returns>
        public bool bUpdateUserWithImage (EditClientViewWithImage clientView)
        {
            DataAccess dataAccess = new DataAccess();

            string sQuery = "UpdateUserDataWithImage";
            SqlParameter[] spArrParameters = new SqlParameter[]
            {
                new SqlParameter("@ClientId", clientView.nClientId),
                new SqlParameter("@ClientName", clientView.sClientName),
                new SqlParameter("@ClientUserName", clientView.sClientUserName),
                new SqlParameter("@DateOfBirth", clientView.dtDateOfBirth),
                new SqlParameter("@GenderId", clientView.nGenderId),
                new SqlParameter("@LanguageId", clientView.nLanguageId),
                new SqlParameter("@UserTypeId", clientView.nUserTypeId),
                new SqlParameter("@PhoneNumber", clientView.sPhoneNumber),
                new SqlParameter ("@Image", clientView.sImage)
            };
            int nResult = dataAccess.nExecuteNonQueryWithParams(sQuery, CommandType.StoredProcedure, spArrParameters);
            return nResult > 0;
        }
        #endregion
        #region
        /// <summary>
        /// updating only image for spacific user
        /// </summary>
        /// <param name="nClientId"> the userId that i will update the image for him </param>
        /// <param name="sImage"> the image name that i will add it </param>
        /// <returns> return the image name </returns>
        public string sUpdateUserImage (int nClientId, string sImage)
        {
            DataAccess dataAccess = new DataAccess();
            string sQuery = "EditUserImage";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@ClientId", nClientId) ,
                new SqlParameter("@Image", sImage)
            };

            var sResult = dataAccess.sExecuteScalarWithParams(sQuery, CommandType.StoredProcedure, parameters);
            if (sResult != null)
            {
                return sResult;
            }
            return "";

        }
        #endregion
        #region
        /// <summary>
        /// Delete image from spacific user 
        /// </summary>
        /// <param name="nClientId"> the userId that i will remove the image from him </param>
        /// <returns></returns>
        public bool vDeleteImageFromUser (int nClientId)
        {
            DataAccess dataAccess = new DataAccess();
            var sQuery = "DeleteImageFromUser";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter ("@ClientId", nClientId)
            };

            int nResult = dataAccess.nExecuteNonQueryWithParams(sQuery, CommandType.StoredProcedure, parameters);
            return nResult > 0;
        }
        #endregion
    }
}

