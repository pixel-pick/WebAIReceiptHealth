using System.Security.Cryptography;
using System.Text;

namespace WebAIReceiptHealth.Services
{
    public class EncryptionService
    {
        private readonly byte[] _key = Encoding.UTF8.GetBytes("12345678901234567890123456789012");
        private readonly byte[] _iv = Encoding.UTF8.GetBytes("1234567890123456");

        public string Encrypt(string text)
        {
            using var aes = Aes.Create();
            using var encryptor = aes.CreateEncryptor(_key, _iv);
            var buffer = Encoding.UTF8.GetBytes(text);
            return Convert.ToBase64String(encryptor.TransformFinalBlock(buffer, 0, buffer.Length));
        }

        public string Decrypt(string cipherText)
        {
            using var aes = Aes.Create();
            using var decryptor = aes.CreateDecryptor(_key, _iv);
            var buffer = Convert.FromBase64String(cipherText);
            return Encoding.UTF8.GetString(decryptor.TransformFinalBlock(buffer, 0, buffer.Length));
        }
    }
}