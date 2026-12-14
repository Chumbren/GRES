using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using GRES.Services.Lifetime.PlatformServices;
using GRES.ViewModels;

namespace GRES.Services.Lifetime.Windows;

public class WindowService(Platform platform, Window window) 
    : ILifetimeService
{
    private readonly Window _currentWindow = window;

    public Platform Platform => platform;


    public void ToggleMaximize()
    {
        _currentWindow.WindowState = _currentWindow.WindowState == WindowState.Maximized
                ? WindowState.Normal
                : WindowState.Maximized;
    }
    public void Minimize()
    {
        _currentWindow.WindowState = WindowState.Minimized;
    }

    public void Close()
    {
        _currentWindow.Close(0);
    }

    public async Task<byte[]> ShowFileDialog()
    {
        var files = await _currentWindow.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions()
        {
            Title = "Выберите файл"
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
