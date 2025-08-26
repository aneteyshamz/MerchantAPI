using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace MerchantAPI.Utilities
{
    public static class Utility
    {
        
        internal static bool ValidateSignature(object p, string signature)
        {
            throw new NotImplementedException();
        }

        internal static string  GenerateMD5Signature(string input)
        {
            // Use input string to calculate MD5 hash
            var md5 = MD5.Create();
            byte[] inputBytes = Encoding.ASCII.GetBytes(input);
            byte[] hashBytes = md5.ComputeHash(inputBytes);

            // Convert the byte array to hexadecimal string
            var sb = new StringBuilder();
            foreach (byte t in hashBytes)
            {
                sb.Append(t.ToString("x2"));
                // To force the hex string to lower-case letters instead of
                // upper-case, use he following line instead:
                // sb.Append(hashBytes[i].ToString("x2"));
            }
            var generatedhash = sb.ToString();
            return generatedhash;
        }

        public static string ComputeSha256Hash(string rawData)
        {
            // Create a SHA256
            using (var sha256Hash = SHA256.Create())
            {
                // ComputeHash - returns byte array
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));

                // Convert byte array to a string
                var builder = new StringBuilder();
                foreach (byte t in bytes)
                {
                    builder.Append(t.ToString("x2"));
                }
                return builder.ToString();
            }
        }

        public static string GenerateHmac(string message, string secret)
        {

            var encoding = new ASCIIEncoding();
            byte[] keyByte = encoding.GetBytes(secret);
            var hmacsha1 = new HMACSHA256(keyByte);
            byte[] messageBytes = encoding.GetBytes(message);
            byte[] hashmessage = hmacsha1.ComputeHash(messageBytes);
            return ByteToString(hashmessage);
        }

        private static string ByteToString(byte[] buff)
        {
            string sbinary = buff.Aggregate("", (current, t) => current + t.ToString("x2"));

            return (sbinary);
        }

        public static bool ValidateHmacSignature(string rawdata, string clientsignature,string secret)
        {
            var signature = GenerateHmac(rawdata, secret);
            var comparer = StringComparer.OrdinalIgnoreCase;

            return 0 == comparer.Compare(signature, clientsignature);
        }
    }
}