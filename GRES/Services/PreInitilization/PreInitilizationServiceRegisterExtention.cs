using System;
using GRES.Services.PreInitilization.Crypto;
using GRES.Services.PreInitilization.Network;
using Microsoft.Extensions.DependencyInjection;

namespace GRES.Services.PreInitilization;

public static class PreInitilizationServiceRegisterExtention
{
    public static ServiceCollection RegisterPreInitilization(this ServiceCollection services)
    {
        services.AddSingleton<QRCodeService>();
        services.AddSingleton<CryptografyService>();
        services.AddSingleton<NetworkService>();
        return services;
    }
}
