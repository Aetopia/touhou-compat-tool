using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Threading.Tasks;
using Touhou.Compat.Tool.Games;
using static System.IO.Path;
using static Windows.Win32.Storage.FileSystem.FILE_FLAGS_AND_ATTRIBUTES;

namespace Touhou.Compat.Tool.Patches.Metadata;

sealed class Neopatch : Patch<Neopatch, Games.Neopatch>
{
    public override string ToString() => "neopatch";

    readonly Task<Dictionary<string, List<ZipArchiveEntry>>> _task;

    private protected override string Uri => "https://github.com/astral4/neopatch/releases/latest/download//neopatch.zip";

    public Neopatch() => _task = Task.Run(async () =>
    {
        Dictionary<string, List<ZipArchiveEntry>> files = [];
        char[] items = [DirectorySeparatorChar, AltDirectorySeparatorChar];

        MemoryStream stream = new(await Bytes, false);
        ZipArchive archive = new(stream, ZipArchiveMode.Read);

        foreach (var file in archive.Entries)
        {
            var path = file.FullName.Trim(items);
            if (string.IsNullOrWhiteSpace(path)) continue;

            if ((file.ExternalAttributes & (int)FILE_ATTRIBUTE_DIRECTORY) != 0)
            {
                files.Add(GetFileName(path), []);
                continue;
            }

            files[path.Split(items)[1]].Add(file);
        }

        return files;
    });

    private protected override Task OnInstallAsync(Game game) => Task.Run(async () =>
    {
        foreach (var file in (await _task)[game.Info.Id])
        {
            var path = Combine(game.Folder, file.Name);
            file.ExtractToFile(path, true);
        }
    });
}