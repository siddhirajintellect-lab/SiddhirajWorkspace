using System.Security.Cryptography;

namespace MiddlewareHandshake.Helpers
{
    public static class HkdfHelper
    {
        public static byte[] DeriveKey(byte[] sharedSecret, byte[] salt, byte[] info, int keyLength)
        {
            // Extract Process. This will purify randomness
            using var hmac = new HMACSHA256(salt);
            byte[] prk = hmac.ComputeHash(sharedSecret);

            // Expand Process. This will actually generates final key. 
            byte[] okm = new byte[keyLength];
            byte[] previousBlock = Array.Empty<byte>();

            int offset = 0;
            byte counter = 1;

            while (offset < keyLength)
            {
                using var hmacExpand = new HMACSHA256(prk);
                byte[] input = previousBlock.Concat(info).Concat(new byte[] { counter }).ToArray();

                previousBlock = hmacExpand.ComputeHash(input);

                int bytesToCopy = Math.Min(previousBlock.Length, keyLength - offset);
                Array.Copy(previousBlock, 0, okm, offset, bytesToCopy);

                offset += bytesToCopy;
                counter++;
            }

            return okm;
        }
    }
}