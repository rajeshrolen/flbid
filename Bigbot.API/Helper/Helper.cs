using System.Text;
using System.Security.Cryptography;
using Bigbot.Core.DBModels;
using Microsoft.AspNetCore.Http.Extensions;
using Azure;
using System.Globalization;

namespace Bigbot.Helper
{
    public class HelperService
    {
        public string GetPwHash(string aPassword)
         {
            using (SHA1 lSHA = SHA1.Create())
            {
                byte[] Byte = Encoding.UTF8.GetBytes(aPassword);
                byte[] hashBytes = lSHA.ComputeHash(Byte);
                StringBuilder sb = new StringBuilder();
                foreach (byte b in hashBytes)
                {
                    sb.Append(b.ToString("x2"));
                }
                return sb.ToString();
            }
        }
      
    }
}
