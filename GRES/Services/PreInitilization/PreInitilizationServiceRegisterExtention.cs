using System;
using GRES.Data;
using GRES.Services.PreInitilization.Auth;
using GRES.Services.PreInitilization.Crypto;
using GRES.Services.PreInitilization.Network;
using Microsoft.Extensions.DependencyInjection;

namespace GRES.Services.PreInitilization;

public static class PreInitilizationServiceRegisterExtention
{
    public static ServiceCollection RegisterPreInitilization(this ServiceCollection services)
    {
        services.AddSingleton<QRCodeService>();
        services.AddSingleton<AuthService>();
        services.AddSingleton<CryptografyKeyService>();
        services.AddSingleton<NetworkService>();
        services.AddDbContext<DBContext>();
        return services;
    }
}
