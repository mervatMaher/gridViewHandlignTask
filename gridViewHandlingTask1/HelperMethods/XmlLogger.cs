using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Web;
using System.Xml.Linq;

namespace gridViewHandlingTask.HelperMethods
{
    public class XmlLogger
    {
        private static string slogFilePath = ConfigurationManager.AppSettings["FilePath"];
        public static void vLog(Exception ex)
        {
            string sUserId = Convert.ToString(HttpContext.Current.Session["UserId"]);
            string folderPath = Path.GetDirectoryName(slogFilePath);


            int nUserId;
            XElement userIdElement;


            XDocument xmlDocument = new XDocument();

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }



            if (File.Exists(slogFilePath))
            {
                xmlDocument = XDocument.Load(slogFilePath);
            }
            else
            {

                xmlDocument = new XDocument(new XElement("ErrorLogs"));
            }



            if(!string.IsNullOrEmpty(sUserId) && int.TryParse(sUserId, out nUserId) )
            {
                userIdElement = new XElement("UserId", nUserId);
            } else
            {
                userIdElement = new XElement("UserId", "Guest");
            }


                XElement errorElement = new XElement("ErrorElement",
                    new XElement("ErrID", Guid.NewGuid()),
                    new XElement("ErrDate", DateTime.Now.ToString("yyyy-MM-dd")),
                    userIdElement,
                    new XElement("ErrPage", HttpContext.Current?.Request?.Url.AbsolutePath ?? "Unknown"),
                    new XElement("ErrorMsg", ex.Message),
                    new XElement("Trace", ex.StackTrace)
                    );
            xmlDocument.Root.Add(errorElement);
            xmlDocument.Save(slogFilePath);

        }
    }
}