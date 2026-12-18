using System.Security.Cryptography;
using System.Text;

namespace EmberATMReconMobile.Services;

public class EncryptionService
{
    private readonly byte[] _key;
    private readonly byte[] _iv;

    public EncryptionService(string key, string iv)
    {
        _key = Encoding.UTF8.GetBytes(key);
        _iv = Encoding.UTF8.GetBytes(iv);

        if (_key.Length != 16)
            throw new ArgumentException(
                "Expected a 16-byte AES key.");

        if (_iv.Length != 16)
            throw new ArgumentException(
                "Expected a 16-byte IV.");
    }

    public string Encrypt(string plainText)
    {
        using Aes aes = Aes.Create();

        aes.Key = _key;
        aes.IV = _iv;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;

        using var encryptor = aes.CreateEncryptor();

        byte[] inputBytes =
            Encoding.UTF8.GetBytes(plainText);

        byte[] encryptedBytes =
            encryptor.TransformFinalBlock(
                inputBytes,
                0,
                inputBytes.Length);

        return Convert.ToBase64String(encryptedBytes);
    }

    public string Decrypt(string encryptedText)
    {
        using Aes aes = Aes.Create();

        aes.Key = _key;
        aes.IV = _iv;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;

        using var decryptor = aes.CreateDecryptor();

        byte[] encryptedBytes =
            Convert.FromBase64String(encryptedText);

        byte[] decryptedBytes =
            decryptor.TransformFinalBlock(
                encryptedBytes,
                0,
                encryptedBytes.Length);

        return Encoding.UTF8
            .GetString(decryptedBytes)
            .Replace("\0", "");
    }
}