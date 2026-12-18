using System;
using System.Security.Cryptography;
using GRES.Services.Lifetime.PlatformServices;

namespace GRES.Services.PreInitilization.Crypto;

public class CryptografyKeyService:IPreInitilizationService
{
    #pragma warning disable CA1822
    public string GenerateKey(int length = 255)
    {
        string key = RandomNumberGenerator.GetHexString(stringLength: length);
        return key;
    } 
    #pragma warning restore CA1822

    #pragma warning disable CA1822
    public string HashedKey(string key)
    {
        string hash = BCrypt.Net.BCrypt.EnhancedHashPassword(key, BCrypt.Net.HashType.SHA256);
        return hash;
    }
    #pragma warning restore CA1822

    #pragma warning disable CA1822
    public bool VerifyHashedKey(string key, string hash)
    {
        bool result = BCrypt.Net.BCrypt.EnhancedVerify(key, hash, BCrypt.Net.HashType.SHA256);
        return result;
    }
    #pragma warning restore CA1822


}
