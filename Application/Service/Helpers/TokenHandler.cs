using Data.Service;
using System.Security.Cryptography;

namespace Application.Service.Helpers;

public class TokenHandler
{
    public static string GenerateToken(string userId)
    {
        var key = Convert.FromBase64String(Config.SecureKey);
        var iv = new byte[16];
        using var aes = Aes.Create();
        aes.Key = key;
        aes.IV = iv;

        var encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
        using var ms = new MemoryStream();
        using var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write);
        using var sw = new StreamWriter(cs);
        sw.Write(userId);
        sw.Flush();
        cs.FlushFinalBlock();
        return Convert.ToBase64String(ms.ToArray());
    }

    public static string? DecryptToken(string? token)
    {
        if (string.IsNullOrEmpty(token))
            return null;

        try
        {
            var key = Convert.FromBase64String(Config.SecureKey);
            var iv = new byte[16];
            using var aes = Aes.Create();
            aes.Key = key;
            aes.IV = iv;

            var decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
            var buffer = Convert.FromBase64String(token);
            using var ms = new MemoryStream(buffer);
            using var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read);
            using var sr = new StreamReader(cs);
            return sr.ReadToEnd();
        }
        catch
        {
            return null;
        }
    }
}