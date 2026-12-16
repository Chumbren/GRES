using System;
using System.Threading.Tasks;
using QRCoder.Core.Generators;
using QRCoder.Core.Renderers;

namespace GRES.Services.PreInitilization.Crypto;

public class QRCodeService : IPreInitilizationService
{
    #pragma warning disable CA1822
    public byte[] Create(string text, int pixels)
    {
        using var generator = new QRCodeGenerator();
        using var data = generator.CreateQrCode(text, QRCodeGenerator.ECCLevel.M);
        
        using var png = new PngByteQRCode(data);
        byte[] bytes = png.GetGraphic(pixels);

        return bytes;
    }
    #pragma warning restore CA1822

}
