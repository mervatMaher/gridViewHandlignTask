using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace gridViewHandlingTask.Dtos
{
    [Serializable]
    public class ClientDto
    {
        public int nClientId { get; set; }
        public string sClientName { get; set; }
        public string sClientUserName { get; set; }
        public DateTime dtDateOfBirth { get; set; }
        public int nGenderId { get; set; }
        public string sGenderDescription { get; set; }
        public int nLanguageId { get; set; }
        public string sLanguageDescription { get; set; }
        public int nUserTypeId { get; set; }
        public string sUserTypeDescription { get; set; }
        public string sPassword { get; set; }
        public string sPhoneNumber { get; set; }
        public string sImage { get; set; }

    }
}