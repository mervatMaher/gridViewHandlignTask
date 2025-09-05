using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace gridViewHandlingTask.HelperMethods
{
    public static class EncryptionHelper
    {
        #region 
        /// <summary>
        /// method for encrypting the whole query string 
        /// </summary>
        /// <param name="plainText"> the query string that wanted to encrypt </param>
        /// <returns></returns>
        public static string sEncryptQueryString(string sPlainText)
        {
            string sKeyFromConfig = ConfigurationManager.AppSettings["EncryptionKey"];

            byte[] bArrSecretKey = Convert.FromBase64String(sKeyFromConfig);

            using (Aes aes = Aes.Create())
            {
                aes.Key = bArrSecretKey;
              
                aes.GenerateIV();
              
                using (ICryptoTransform encryptor = aes.CreateEncryptor())
                {
                    byte[] bArrplainBytes = Encoding.UTF8.GetBytes(sPlainText);

                    byte[] bArrCipherBytes = encryptor.TransformFinalBlock(bArrplainBytes, 0, bArrplainBytes.Length);

                    byte[] bArrcombined = new byte[aes.IV.Length + bArrCipherBytes.Length];

                    Buffer.BlockCopy(aes.IV, 0, bArrcombined, 0, aes.IV.Length);
                    Buffer.BlockCopy(bArrCipherBytes, 0, bArrcombined, aes.IV.Length, bArrCipherBytes.Length);

                   
                    return HttpServerUtility.UrlTokenEncode(bArrcombined);
                }
            }
        }
        #endregion

        #region
        /// <summary>
        /// method helper to decrypt the query string that we encrypted for security 
        /// </summary>
        /// <param name="encryptedText"> the encrypted text </param>
        /// <returns></returns>
        public static string sDecryptQueryString(string sEncryptedText)
        {
            if (string.IsNullOrEmpty(sEncryptedText))
                return null;

           
            byte[] bArrFullEncryptedText = HttpServerUtility.UrlTokenDecode(sEncryptedText);

            if (bArrFullEncryptedText == null || bArrFullEncryptedText.Length == 0)
                return null;

            string sKeyFromConfig = ConfigurationManager.AppSettings["EncryptionKey"];
            byte[] bArrSecretKey = Convert.FromBase64String(sKeyFromConfig);

            using (Aes aes = Aes.Create())
            {
                aes.Key = bArrSecretKey;
                byte[] bArrIv = new byte[aes.BlockSize / 8];
                byte[] bArrMainDataEncryptedText = new byte[bArrFullEncryptedText.Length - bArrIv.Length];

                Buffer.BlockCopy(bArrFullEncryptedText, 0, bArrIv, 0, bArrIv.Length);
                Buffer.BlockCopy(bArrFullEncryptedText, bArrIv.Length, bArrMainDataEncryptedText, 0, bArrMainDataEncryptedText.Length);

                aes.IV = bArrIv;

                // Decrypt
                using (ICryptoTransform decryptor = aes.CreateDecryptor())
                {
                    byte[] decryptedBytes = decryptor.TransformFinalBlock(bArrMainDataEncryptedText, 0, bArrMainDataEncryptedText.Length);
                    return Encoding.UTF8.GetString(decryptedBytes);
                }
            }
        }

        #endregion
    }
}