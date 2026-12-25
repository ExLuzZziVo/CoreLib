#region

using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using CoreLib.CORE.Helpers.StringHelpers;
using CoreLib.CORE.Interfaces;

#endregion

namespace CoreLib.CORE.Helpers.CryptoHelpers
{
    /// <summary>
    /// A helper class that encrypts/decrypts strings or objects using AES
    /// </summary>
    public class CryptoService: ICryptoService
    {
        protected readonly string Key;
        protected readonly byte[] Salt;

#if NETSTANDARD2_1_OR_GREATER || NETCOREAPP3_0_OR_GREATER
        private const int NONCE_SIZE = 12;
        private const int TAG_SIZE = 16;

        private byte[] GenerateKey => Rfc2898DeriveBytes.Pbkdf2(Key, Salt, 131072, HashAlgorithmName.SHA512, 32);
#endif

        /// <summary>
        /// A helper class that encrypts/decrypts strings or objects using AES
        /// </summary>
        /// <param name="key">Key</param>
        /// <param name="salt">Salt</param>
        /// <exception cref="ArgumentNullException"><paramref name="key"/> or <paramref name="salt"/> is null or empty or whitespace</exception>
        public CryptoService(string key, string salt)
        {
            if (key.IsNullOrEmptyOrWhiteSpace())
            {
                throw new ArgumentNullException(nameof(key));
            }

            if (salt.IsNullOrEmptyOrWhiteSpace())
            {
                throw new ArgumentNullException(nameof(salt));
            }

            Salt = Encoding.Unicode.GetBytes(salt);
            Key = key;
        }

        /// <summary>
        /// A helper class that encrypts/decrypts strings or objects using AES
        /// </summary>
        /// <param name="key">Key</param>
        /// <param name="salt">Salt</param>
        /// <exception cref="ArgumentNullException"><paramref name="key"/> is null or empty or whitespace, or <paramref name="salt"/> is null or empty</exception>
        public CryptoService(string key, byte[] salt)
        {
            if (key.IsNullOrEmptyOrWhiteSpace())
            {
                throw new ArgumentNullException(nameof(key));
            }

            if (salt == null || salt.Length == 0)
            {
                throw new ArgumentNullException(nameof(salt));
            }

            Salt = salt;
            Key = key;
        }

        public Task<string> EncryptStringAsync(string str)
        {
            return Task.Run(() => EncryptString(str));
        }

        public virtual string EncryptString(string str)
        {
#if NETSTANDARD2_1_OR_GREATER || NETCOREAPP3_0_OR_GREATER
            var dataToEncrypt = Encoding.UTF8.GetBytes(str);

            var key = GenerateKey;

            var nonce = new byte[NONCE_SIZE];
            var encryptedData = new byte[dataToEncrypt.Length];
            var tag = new byte[TAG_SIZE];

            RandomNumberGenerator.Fill(nonce);

            try
            {
                using (var aesGcm = new AesGcm(key, TAG_SIZE))
                {
                    aesGcm.Encrypt(nonce, dataToEncrypt, encryptedData, tag);
                }

                var result = new byte[NONCE_SIZE + encryptedData.Length + TAG_SIZE];

                Buffer.BlockCopy(nonce, 0, result, 0, NONCE_SIZE);
                Buffer.BlockCopy(encryptedData, 0, result, NONCE_SIZE, encryptedData.Length);
                Buffer.BlockCopy(tag, 0, result, NONCE_SIZE + encryptedData.Length, TAG_SIZE);

                return Convert.ToBase64String(result);
            }
            finally
            {
                CryptographicOperations.ZeroMemory(dataToEncrypt);
                CryptographicOperations.ZeroMemory(key);
            }
#else
            using (var msEncrypt = new MemoryStream())
            {
                using (var csEncrypt =
                       new CryptoStream(msEncrypt, CreateEncryptor(msEncrypt), CryptoStreamMode.Write))
                {
                    using (var swEncrypt = new StreamWriter(csEncrypt))
                    {
                        swEncrypt.Write(str);
                    }
                }

                return Convert.ToBase64String(msEncrypt.ToArray());
            }
#endif
        }

        public virtual Task<string> DecryptStringAsync(string str)
        {
            return Task.Run(() => DecryptString(str));
        }

        public string DecryptString(string str)
        {
            try
            {
                return DecryptStringInternal(str);
            }
            catch
            {
                return string.Empty;
            }
        }

// SYSLIB0041 Temp Solution to migrate
#if NETSTANDARD2_1_OR_GREATER || NETCOREAPP3_0_OR_GREATER
        [Obsolete]
        private ICryptoTransform CreateLegacyDecryptor(Stream s)
        {
            using (var key = new Rfc2898DeriveBytes(Key, Salt))
            {
                using (var aesAlg = Aes.Create())
                {
                    aesAlg.Key = key.GetBytes(aesAlg.KeySize / 8);
                    aesAlg.IV = ReadByteArray(s);

                    return aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);
                }
            }
        }

        [Obsolete]
        private ICryptoTransform CreateLegacyDecryptor_2(Stream s)
        {
            using (var aesAlg = Aes.Create())
            {
                aesAlg.Key = Rfc2898DeriveBytes.Pbkdf2(Key, Salt, 4096, HashAlgorithmName.SHA512, aesAlg.KeySize / 8);
                aesAlg.IV = ReadByteArray(s);

                return aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);
            }
        }
#else
        /// <summary>
        /// Method that creates AES encryptor
        /// </summary>
        /// <param name="s">Data stream</param>
        /// <returns>AES encryptor</returns>
        private ICryptoTransform CreateEncryptor(Stream s)
        {
            using (var key = new Rfc2898DeriveBytes(Key, Salt))
            {
                using (var aesAlg = Aes.Create())
                {
                    aesAlg.Key = key.GetBytes(aesAlg.KeySize / 8);

                    s.Write(BitConverter.GetBytes(aesAlg.IV.Length), 0, sizeof(int));
                    s.Write(aesAlg.IV, 0, aesAlg.IV.Length);

                    return aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);
                }
            }
        }

        /// <summary>
        /// Method that creates AES decryptor
        /// </summary>
        /// <param name="s">Data stream</param>
        /// <returns>AES decryptor</returns>
        private ICryptoTransform CreateDecryptor(Stream s)
        {
            using (var key = new Rfc2898DeriveBytes(Key, Salt))
            {
                using (var aesAlg = Aes.Create())
                {
                    aesAlg.Key = key.GetBytes(aesAlg.KeySize / 8);
                    aesAlg.IV = ReadByteArray(s);

                    return aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);
                }
            }
        }
#endif

        /// <summary>
        /// A helper method that reads the IV from data stream
        /// </summary>
        /// <param name="s">Data stream</param>
        /// <returns>Buffer that contains the IV</returns>
        protected static byte[] ReadByteArray(Stream s)
        {
            var rawLength = new byte[sizeof(int)];

            if (s.Read(rawLength, 0, rawLength.Length) != rawLength.Length)
            {
                throw new SystemException("Stream did not contain properly formatted byte array");
            }

            var buffer = new byte[BitConverter.ToInt32(rawLength, 0)];

            if (s.Read(buffer, 0, buffer.Length) != buffer.Length)
            {
                throw new SystemException("Byte array was not read properly");
            }

            return buffer;
        }

        public bool TryDecryptString(string str, out string decryptedString)
        {
            try
            {
                decryptedString = DecryptStringInternal(str);

                return true;
            }
            catch
            {
                decryptedString = string.Empty;

                return false;
            }
        }

        protected virtual string DecryptStringInternal(string str)
        {
            var bytes = Convert.FromBase64String(str);

#if NETSTANDARD2_1_OR_GREATER || NETCOREAPP3_0_OR_GREATER
            // SYSLIB0041 Temp Solution to migrate
            try
            {
                var key = GenerateKey;

                if (bytes.Length < NONCE_SIZE + TAG_SIZE)
                {
                    throw new CryptographicException("The encrypted data is invalid.");
                }

                var nonce = new byte[NONCE_SIZE];
                var encryptedData = new byte[bytes.Length - NONCE_SIZE - TAG_SIZE];
                var tag = new byte[TAG_SIZE];

                Buffer.BlockCopy(bytes, 0, nonce, 0, NONCE_SIZE);
                Buffer.BlockCopy(bytes, NONCE_SIZE, encryptedData, 0, encryptedData.Length);
                Buffer.BlockCopy(bytes, NONCE_SIZE + encryptedData.Length, tag, 0, TAG_SIZE);

                var decryptedData = new byte[encryptedData.Length];

                try
                {
                    using (var aesGcm = new AesGcm(key, TAG_SIZE))
                    {
                        aesGcm.Decrypt(nonce, encryptedData, tag, decryptedData);
                    }

                    return Encoding.UTF8.GetString(decryptedData);
                }
                finally
                {
                    CryptographicOperations.ZeroMemory(key);
                    CryptographicOperations.ZeroMemory(decryptedData);
                }
            }
            catch
            {
                try
                {
                    using (var msDecrypt = new MemoryStream(bytes))
                    {
                        using (var csDecrypt =
#pragma warning disable CS0612
                               new CryptoStream(msDecrypt, CreateLegacyDecryptor_2(msDecrypt), CryptoStreamMode.Read))
#pragma warning restore CS0612
                        {
                            using (var srDecrypt = new StreamReader(csDecrypt))
                            {
                                return srDecrypt.ReadToEnd();
                            }
                        }
                    }
                }
                catch
                {
                    using (var msDecrypt = new MemoryStream(bytes))
                    {
                        using (var csDecrypt =
#pragma warning disable CS0612
                               new CryptoStream(msDecrypt, CreateLegacyDecryptor(msDecrypt), CryptoStreamMode.Read))
#pragma warning restore CS0612
                        {
                            using (var srDecrypt = new StreamReader(csDecrypt))
                            {
                                return srDecrypt.ReadToEnd();
                            }
                        }
                    }
                }
            }
#else
            using (var msDecrypt = new MemoryStream(bytes))
            {
                using (var csDecrypt =
                       new CryptoStream(msDecrypt, CreateDecryptor(msDecrypt), CryptoStreamMode.Read))
                {
                    using (var srDecrypt = new StreamReader(csDecrypt))
                    {
                        return srDecrypt.ReadToEnd();
                    }
                }
            }
#endif
        }
    }
}
