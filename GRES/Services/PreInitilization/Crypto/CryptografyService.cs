using System;
using System.Security.Cryptography;
using GRES.Services.Lifetime.PlatformServices;

namespace GRES.Services.PreInitilization.Crypto;

public class CryptografyService:IPreInitilizationService
{
    #pragma warning disable CA1822
    public string GenerateToken()
    {
        string token = RandomNumberGenerator.GetHexString(stringLength: 255);
        return token;
    } 
    #pragma warning restore CA1822

}
