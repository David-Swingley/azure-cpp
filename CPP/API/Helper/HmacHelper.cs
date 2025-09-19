using System;
using System.Security.Cryptography;
using System.Text;

namespace CPP.API.Helper
{
    public class HmacHelper
    {
        public static string GenerateHmac(
            string input,
            byte[] hmacKey,
            Func<byte[], HMAC> hmacFunctionCreateFunc = null,
            Encoding encoding = null,
            bool toBase64 = true)
        {
            if (hmacKey == null)
            {
                throw new ArgumentNullException(nameof(hmacKey));
            }

            input ??= string.Empty;
            hmacFunctionCreateFunc ??= key => new HMACSHA256(key);
            encoding ??= Encoding.UTF8;

            using var hashFunction = hmacFunctionCreateFunc(hmacKey);

            byte[] inputBytes = encoding.GetBytes(input);
            byte[] hashedBytes = hashFunction.ComputeHash(inputBytes);

            return toBase64 ?
                Convert.ToBase64String(hashedBytes) :
                Convert.ToHexString(hashedBytes);
        }
    }
}
