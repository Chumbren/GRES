using System;
using GRES.Services.PreInitilization.Crypto;
using Microsoft.Extensions.DependencyInjection;

namespace GRES.Services.PreInitilization;

public static class PreInitilizationServiceRegisterExtention
{
    public static ServiceCollection RegisterPreInitilization(this ServiceCollection services)
    {
        services.AddSingleton<QRCodeService>();
        services.AddSingleton<CryptografyService>();
        return services;
    }
}
