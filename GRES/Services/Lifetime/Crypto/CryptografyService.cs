using System;
using System.Security.Cryptography;
using GRES.Services.Lifetime.PlatformServices;

namespace GRES.Services.Lifetime.Crypto;

public class CryptografyService(Platform platform):ILifetimeService
{
    public Platform Platform { get; set; } = platform;

    public static string GenerateToken()
    {
        string token = RandomNumberGenerator.GetHexString(stringLength: 255);
        return token;
    } 
}
