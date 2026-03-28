using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace Web_master.Code
{
    public class Encode
    {
        public static string EncodePassword(string originalPassword)
        {
            string strmsg = string.Empty;
            byte[] encode = new byte[originalPassword.Length];
            encode = Encoding.UTF8.GetBytes(originalPassword);
            strmsg = Convert.ToBase64String(encode);
            return strmsg;
        }
        public static string DecodePassword(string encodedData)
        {
            string decryptpwd = string.Empty;
            UTF8Encoding encodepwd = new UTF8Encoding();
            Decoder Decode = encodepwd.GetDecoder();
            byte[] todecode_byte = Convert.FromBase64String(encodedData);
            int charCount = Decode.GetCharCount(todecode_byte, 0, todecode_byte.Length);
            char[] decoded_char = new char[charCount];
            Decode.GetChars(todecode_byte, 0, todecode_byte.Length, decoded_char, 0);
            decryptpwd = new String(decoded_char);
            return decryptpwd;
        }

    }

}