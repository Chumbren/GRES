using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Platform.Storage;
using GRES.Services.Lifetime.PlatformServices;

namespace GRES.Services.Lifetime.PlatformServices;

public class FileDialogService(Platform platform) : ILifetimeService
{
    public Platform Platform => platform;

    public async Task<byte[]> ShowFileDialog(ReadOnlyCollection<FilePickerFileType> filter)
    {
        var topLevel = platform.GetTopLevel();
        if(topLevel == null)
            return [];

        var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions()
        {
            Title = "Выберите файл",
            FileTypeFilter = filter
        });

        byte[] bytes = [];
        if(files.Count == 1)
        {
            var file = files[0];
            await using Stream stream = await file.OpenReadAsync();
            using BinaryReader reader = new(stream);
            bytes = ReadAllBytes(reader);
        }

        return bytes;
    }

    private byte[] ReadAllBytes(BinaryReader reader)
    {
        IEnumerable<byte> bytes = [];
        Span<byte> buffer = stackalloc byte[255];
        int @byte = -1;
        while ((@byte = reader.Read(buffer)) > 0)
            bytes = bytes.Union(buffer.ToArray());
        
        return [.. bytes];
    }
}
