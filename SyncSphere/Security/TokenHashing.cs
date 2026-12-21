using System.Security.Cryptography;
using System.Text;

namespace SyncSphere.Security
{
    public static class TokenHashing
    {
        public static string ComputeSha256(string token)
        {
            using (var sha256 = SHA256.Create())
            {
                var hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(token));
                var result = new StringBuilder(hash.Length * 2);

                foreach (var value in hash)
                {
                    result.Append(value.ToString("x2"));
                }

                return result.ToString();
            }
        }
    }
}
