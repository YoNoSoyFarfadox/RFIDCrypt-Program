using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace cryptoUtils
{
    public class CipherTool
    {
        private static CipherTool instance;

        private CipherTool() { }

        public static CipherTool GetInstance()
        {
            if (instance == null)
                instance = new CipherTool();

            return instance;
        }

        /// ============================================================
        /// ENCRIPTAR
        /// archivo.ext → archivo.ext.fpc (REEMPLAZA al original)
        /// ============================================================
        public void EncryptFile(string inputPath, string uid, byte[] userKey, byte[] masterKey)
        {
            if (userKey == null || userKey.Length == 0)
                throw new ArgumentException("userKey inválida.");

            string tempEncrypted = inputPath + ".tmpenc";
            string finalOutput = inputPath + ".fpc";

            // Crear archivo temporal encriptado
            using (FileStream input = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
            using (FileStream output = new FileStream(tempEncrypted, FileMode.Create, FileAccess.Write))
            using (Aes aes = Aes.Create())
            {
                aes.KeySize = 256;
                aes.Key = NormalizeKey(userKey);
                aes.GenerateIV();

                // Guardar IV al inicio
                output.Write(aes.IV, 0, aes.IV.Length);

                using CryptoStream crypto =
                    new CryptoStream(output, aes.CreateEncryptor(), CryptoStreamMode.Write);

                input.CopyTo(crypto);
            }

            // Borrar archivo original y renombrar el temporal como .fpc
            File.Delete(inputPath);
            File.Move(tempEncrypted, finalOutput);
        }

        /// ============================================================
        /// DESENCRIPTAR
        /// archivo.ext.fpc → archivo.ext (REEMPLAZA al .fpc)
        /// ============================================================
        public void DecryptFile(string inputPath, string uid, byte[] userKey, byte[] masterKey)
        {
            if (userKey == null || userKey.Length == 0)
                throw new ArgumentException("userKey inválida.");

            if (!inputPath.EndsWith(".fpc", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("El archivo no tiene la extensión .fpc.");

            string outputPath = inputPath.Substring(0, inputPath.Length - 4); // quita .fpc
            string tempDecrypted = outputPath + ".tmpdec";

            using (FileStream input = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
            {
                // Leer IV
                byte[] iv = new byte[16];
                int read = input.Read(iv, 0, iv.Length);
                if (read != 16)
                    throw new InvalidDataException("Archivo .fpc corrupto (IV inválido).");

                using (Aes aes = Aes.Create())
                {
                    aes.KeySize = 256;
                    aes.Key = NormalizeKey(userKey);
                    aes.IV = iv;

                    using CryptoStream crypto =
                        new CryptoStream(input, aes.CreateDecryptor(), CryptoStreamMode.Read);

                    using FileStream output = new FileStream(tempDecrypted, FileMode.Create, FileAccess.Write);
                    crypto.CopyTo(output);
                }
            }

            // Eliminar archivo .fpc y restaurar extensión original
            File.Delete(inputPath);
            File.Move(tempDecrypted, outputPath);
        }

        /// Ajusta la clave a 32 bytes (AES-256)
        private byte[] NormalizeKey(byte[] key)
        {
            if (key.Length == 32) return key;
            if (key.Length > 32)
            {
                var rv = new byte[32];
                Buffer.BlockCopy(key, 0, rv, 0, 32);
                return rv;
            }

            using SHA256 sha = SHA256.Create();
            return sha.ComputeHash(key);
        }
    }
}
