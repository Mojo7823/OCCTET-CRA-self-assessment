using IdentityPasswordGenerator;
using Microsoft.AspNetCore.Identity;
using System.Security.Cryptography;
using System.Text;

namespace exp.Backend.Helpers
{
    public class GenerateAccessCode
    {
        //public static string GeneratePassword()
        //{
        //    int[] segments = { 8, 4, 4, 4, 12 };
        //    var sb = new StringBuilder();

        //    foreach (var seg in segments)
        //    {
        //        sb.Append(RandomString(seg));
        //        sb.Append('-');
        //    }

        //    sb.Length--;
        //    return sb.ToString();
        //}
        public static string GeneratePassword()
        {
            int[] segments = { 8, 4, 4, 4, 12 };
            var sb = new StringBuilder();

            foreach (var seg in segments)
            {
                var passwordGenerator = new PasswordGenerator();
                var options = new PasswordOptions
                {
                    RequiredLength = seg,
                    RequireDigit = false,
                    RequireLowercase = true,
                    RequireUppercase = true,
                    RequireNonAlphanumeric = false,
                    RequiredUniqueChars = 0
                };
                var password = passwordGenerator.GeneratePassword(options);
                password = ReplaceSpecialChars(password);
                sb.Append(password);
                sb.Append('-');
            }

            sb.Length--;
            return sb.ToString();

        }
        private static string ReplaceSpecialChars(string input)
        {
            const string letters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";

            var result = input.ToCharArray();
            var bytes = new byte[result.Length];

            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(bytes);
            }

            for (int i = 0; i < result.Length; i++)
            {
                if (!char.IsLetterOrDigit(result[i]))
                {
                    result[i] = letters[bytes[i] % letters.Length];
                }
            }

            return new string(result);
        }
    }
}
