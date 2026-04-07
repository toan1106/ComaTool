using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Comma.GH.Container
{
    public static class CommaSecurity
    {
       public static string Encrypt(string plainText, string password)
        {
            byte[] iv = new byte[16];
            byte[] key;

            // Tạo khóa AES từ mật khẩu
            using (var keyGenerator = new Rfc2898DeriveBytes(password, iv, 10000))
            {
                key = keyGenerator.GetBytes(32); // AES cần khóa 256 bit (32 bytes)
            }

            using (var aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;

                using (var encryptor = aes.CreateEncryptor(aes.Key, aes.IV))
                {
                    using (var ms = new MemoryStream())
                    {
                        using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                        {
                            using (var sw = new StreamWriter(cs))
                            {
                                sw.Write(plainText);
                            }

                            return Convert.ToBase64String(ms.ToArray());
                        }
                    }
                }
            }
        }

       public static string Decrypt(string cipherText, string password)
        {
            byte[] iv = new byte[16];
            byte[] key;

            // Tạo khóa AES từ mật khẩu
            using (var keyGenerator = new Rfc2898DeriveBytes(password, iv, 10000))
            {
                key = keyGenerator.GetBytes(32);
            }

            using (var aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;

                using (var decryptor = aes.CreateDecryptor(aes.Key, aes.IV))
                {
                    using (var ms = new MemoryStream(Convert.FromBase64String(cipherText)))
                    {
                        using (var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                        {
                            using (var sr = new StreamReader(cs))
                            {
                                return sr.ReadToEnd();
                            }
                        }
                    }
                }
            }
        }
    }
}
