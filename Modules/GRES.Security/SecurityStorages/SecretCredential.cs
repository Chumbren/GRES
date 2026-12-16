using System;

namespace GRES.Security.SecurityStorages;

public readonly struct SecretCredential(string username, string secret)
{
    public readonly string Username = username;
    public readonly string Secret = secret;
}
