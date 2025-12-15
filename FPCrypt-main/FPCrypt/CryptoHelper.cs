using System;
using System.Security.Cryptography;

public static class CryptoHelper
{
    // Deriva una clave simétrica desde la contraseña (PBKDF2)
    public static byte[] DeriveKeyFromPassword(string password, byte[] salt, int iterations = 150_000, int keyLen = 32)
    {
        using var kdf = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256);
        return kdf.GetBytes(keyLen);
    }

    // Cifra datos con AES-GCM (autenticado)
    public static (byte[] ciphertext, byte[] iv, byte[] tag) AesGcmEncrypt(byte[] key, byte[] plaintext, byte[]? associatedData = null)
    {
        var iv = RandomNumberGenerator.GetBytes(12);
        var tag = new byte[16];
        var cipher = new byte[plaintext.Length];
        using var aes = new AesGcm(key);
        aes.Encrypt(iv, plaintext, cipher, tag, associatedData);
        return (cipher, iv, tag);
    }

    // Descifra datos con AES-GCM
    public static byte[] AesGcmDecrypt(byte[] key, byte[] ciphertext, byte[] iv, byte[] tag, byte[]? associatedData = null)
    {
        var plain = new byte[ciphertext.Length];
        using var aes = new AesGcm(key);
        aes.Decrypt(iv, ciphertext, tag, plain, associatedData);
        return plain;
    }

    // Genera bytes aleatorios (para claves, salt, etc.)
    public static byte[] GenerateRandomBytes(int len = 32) => RandomNumberGenerator.GetBytes(len);
}
