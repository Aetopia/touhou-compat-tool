using System;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using Touhou.Compat.Tool.Extensions;
using Windows.Win32.Storage.FileSystem;
using static System.IO.Path;
using static System.IO.SearchOption;
using static Windows.Win32.PInvoke;

namespace Touhou.Compat.Tool.Games;

sealed class Game
{
    internal Info Info { get; }
    internal string File { get; }
    internal string Folder { get; }

    Game(string file, Info info)
    {
        (File, Info, Folder) = (file, info, GetDirectoryName(file));
    }

    internal static async Task SearchAsync(string path, Action<Game> callback)
    {
        var (hashes, sizes) = await Info.GetAsync();
        using ThreadLocal<SHA256> sha256 = new(SHA256.Create, true);

        await AllDirectories.EnumerateAsync(path, "*.exe", file =>
        {
            unsafe
            {
                WIN32_FILE_ATTRIBUTE_DATA data = new();
                fixed (char* ptr = file) GetFileAttributesEx(ptr, 0, &data);

                if (!sizes.ContainsKey(data.nFileSizeLow))
                    return;

                var hash = sha256.Value.ComputeHash(file);

                if (!hashes.TryGetValue(hash, out var info))
                    return;

                callback(new(file, info));
            }
        });
    }
}