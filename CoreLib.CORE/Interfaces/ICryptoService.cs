#region

using System.IO;
using System.Threading.Tasks;

#endregion

namespace CoreLib.CORE.Interfaces
{
    public interface ICryptoService
    {
        /// <summary>
        /// Encrypts string asynchronously
        /// </summary>
        /// <param name="str">String to encrypt</param>
        /// <returns>A task that represents the asynchronous string encryption operation</returns>
        Task<string> EncryptStringAsync(string str);

        /// <summary>
        /// Encrypts string
        /// </summary>
        /// <param name="str">String to encrypt</param>
        /// <returns>Encrypted string</returns>
        string EncryptString(string str);

        /// <summary>
        /// Decrypts string asynchronously
        /// </summary>
        /// <param name="str">String to decrypt</param>
        /// <returns>A task that represents the asynchronous string decryption operation. If decryption was failed, the resulted string will be null</returns>
        Task<string> DecryptStringAsync(string str);

        /// <summary>
        /// Decrypts string
        /// </summary>
        /// <param name="str">String to decrypt</param>
        /// <returns>Decrypted string. If decryption was failed, returns null</returns>
        string DecryptString(string str);

        /// <summary>
        /// Decrypts string
        /// </summary>
        /// <param name="str">String to decrypt</param>
        /// <param name="decryptedString">Decrypted string</param>
        /// <returns>True if string is decrypted successfully</returns>
        bool TryDecryptString(string str, out string decryptedString);
    }
}
