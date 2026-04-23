using System.Text;

namespace DotnetApi.Services
{
    public class CryptoService
    {
        public string Encrypt(string message)
        {
            var bytes = Encoding.UTF8.GetBytes(message);
            return Convert.ToBase64String(bytes);
        }

        public string Decrypt(string encryptedMessage)
        {
            var bytes = Convert.FromBase64String(encryptedMessage);
            return Encoding.UTF8.GetString(bytes);
        }
    }
}
