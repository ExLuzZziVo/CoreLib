#region

using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using OpenGost.Security.Cryptography;

#endregion

namespace CoreLib.CORE.Helpers.CryptoHelpers
{
    /// <summary>
    /// Класс для шифрования строк и объектов с помощью шифра Кузнечик (ГОСТ 34.12-2015). Чтобы использовать этот класс, необходимо вызвать метод <see cref="OpenGostCryptoConfig.ConfigureCryptographicServices"/> при запуске приложения
    /// </summary>
    public class GostCryptoService: CryptoService
    {
        public GostCryptoService(string key, string salt): base(key, salt) { }

        public GostCryptoService(string key, byte[] salt): base(key, salt) { }

        public override string EncryptString(string str)
        {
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
        }

        protected override string DecryptStringInternal(string str)
        {
            var bytes = Convert.FromBase64String(str);

            // SYSLIB0041 Temp Solution to migrate
            try
            {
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
            }
            catch
            {
                using (var msDecrypt = new MemoryStream(bytes))
                {
                    using (var csDecrypt =
#pragma warning disable CS0612
                           new CryptoStream(msDecrypt, CreateDecryptor(msDecrypt, true), CryptoStreamMode.Read))
#pragma warning restore CS0612
                    {
                        {
                            using (var srDecrypt = new StreamReader(csDecrypt))
                            {
                                return srDecrypt.ReadToEnd();
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Method that creates GOST encryptor
        /// </summary>
        /// <param name="s">Data stream</param>
        /// <returns>GOST encryptor</returns>
        private ICryptoTransform CreateEncryptor(Stream s)
        {
            using (var gostAlg = Grasshopper.Create())
            {
                gostAlg.Key = GenerateKey(gostAlg.KeySize / 8);
                s.Write(BitConverter.GetBytes(gostAlg.IV.Length), 0, sizeof(int));
                s.Write(gostAlg.IV, 0, gostAlg.IV.Length);

                return gostAlg.CreateEncryptor(gostAlg.Key, gostAlg.IV);
            }
        }

        /// <summary>
        /// Method that creates GOST decryptor
        /// </summary>
        /// <param name="s">Data stream</param>
        /// <param name="useLegacyKeyGenerator">Used for backward compatibility. Default value: false</param>
        /// <returns>GOST decryptor</returns>
        private ICryptoTransform CreateDecryptor(Stream s, bool useLegacyKeyGenerator = false)
        {
            using (var gostAlg = Grasshopper.Create())
            {
                gostAlg.Key = useLegacyKeyGenerator
#pragma warning disable CS0612
                    ? GenerateLegacyKey(gostAlg.KeySize / 8)
#pragma warning restore CS0612
                    : GenerateKey(gostAlg.KeySize / 8);

                gostAlg.IV = ReadByteArray(s);

                return gostAlg.CreateDecryptor(gostAlg.Key, gostAlg.IV);
            }
        }

        /// <summary>
        /// Генерирует ключ шифрования на основе заданного ключа и соли
        /// </summary>
        /// <param name="keySize">Размер ключа</param>
        /// <returns>Ключ</returns>
        [Obsolete]
        private byte[] GenerateLegacyKey(int keySize)
        {
            using (var hash = Streebog512.Create())
            {
                var keyBytes = Encoding.Unicode.GetBytes(Key);

                var keyWithSalt = new byte[Salt.Length + keyBytes.Length];

                Salt.CopyTo(keyWithSalt, 0);
                keyBytes.CopyTo(keyWithSalt, Salt.Length);

                var gostKey = new byte[keySize];

                Buffer.BlockCopy(hash.ComputeHash(keyWithSalt), 0, gostKey, 0, keySize);

                return gostKey;
            }
        }

        private byte[] GenerateKey(int keySize)
        {
            const int ITERATIONS = 131072;
            const int HASH_SIZE = 64;

            var keyBytes = Encoding.Unicode.GetBytes(Key);

            var blockCount = (keySize + HASH_SIZE - 1) / HASH_SIZE;

            var result = new byte[keySize];
            var saltBlock = new byte[Salt.Length + 4];

            Buffer.BlockCopy(Salt, 0, saltBlock, 0, Salt.Length);

            byte[] u = null;
            byte[] t = null;

            try
            {
                using (var hmac = new HMACStreebog512(keyBytes))
                {
                    var offset = 0;

                    for (var block = 1; block <= blockCount; block++)
                    {
                        // INT(i): 4-byte big-endian block index.
                        var index = Salt.Length;

                        saltBlock[index] = (byte)(block >> 24);
                        saltBlock[index + 1] = (byte)(block >> 16);
                        saltBlock[index + 2] = (byte)(block >> 8);
                        saltBlock[index + 3] = (byte)block;

                        // U1 = PRF(P, S || INT(i)).
                        u = hmac.ComputeHash(saltBlock);

                        t = (byte[])u.Clone();

                        // Uj = PRF(P, Uj-1).
                        for (var iteration = 1; iteration < ITERATIONS; iteration++)
                        {
                            var nextU = hmac.ComputeHash(u);

                            ZeroMemory(u);

                            u = nextU;

                            // Ti = U1 XOR U2 XOR ... XOR Uc.
                            for (var j = 0; j < HASH_SIZE; j++)
                            {
                                t[j] ^= u[j];
                            }
                        }

                        var bytesToCopy = Math.Min(HASH_SIZE, keySize - offset);

                        Buffer.BlockCopy(t, 0, result, offset, bytesToCopy);

                        offset += bytesToCopy;

                        ZeroMemory(u);
                        ZeroMemory(t);

                        u = null;
                        t = null;
                    }

                    return result;
                }
            }
            catch
            {
                ZeroMemory(result);

                throw;
            }
            finally
            {
                ZeroMemory(saltBlock);

                if (u != null)
                {
                    ZeroMemory(u);
                }

                if (t != null)
                {
                    ZeroMemory(t);
                }
            }

            void ZeroMemory(byte[] buffer)
            {
#if NETSTANDARD2_1_OR_GREATER || NETCOREAPP2_1_OR_GREATER
                CryptographicOperations.ZeroMemory(buffer);
#else
                Array.Clear(buffer, 0, buffer.Length);
#endif
            }
        }
    }
}
