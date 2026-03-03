using System.Security.Cryptography;
using System.Text;

namespace ScratchManager.Utility
{

    public class Encryption(string key)
    {
        
        private readonly byte[] _key = Encoding.UTF8.GetBytes(key);

        public (string EncryptedText, string IvBase64) AesEncrypt(string plainText)
        {
            using var aes = Aes.Create();
            aes.Key = _key;
            aes.GenerateIV();
            var ivBase64 = Convert.ToBase64String(aes.IV);

            using var encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
            using var ms = new MemoryStream();
            using var cryptoStream = new CryptoStream(ms, encryptor, CryptoStreamMode.Write);
            using var sw = new StreamWriter(cryptoStream);
            sw.Write(plainText);
            sw.Close();

            var encryptedText = Convert.ToBase64String(ms.ToArray());
            return (encryptedText, ivBase64);
        }

        public string AesDecrypt(string cipherText, string ivBase64)
        {
            using var aes = Aes.Create();
            aes.Key = _key;
            aes.IV = Convert.FromBase64String(ivBase64); 

            using var decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
            using var ms = new MemoryStream(Convert.FromBase64String(cipherText));
            using var cryptoStream = new CryptoStream(ms, decryptor, CryptoStreamMode.Read);
            using var sr = new StreamReader(cryptoStream);
            return sr.ReadToEnd();
        }

    }

}
