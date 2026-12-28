using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Threading.Tasks;
using Touhou.Compat.Tool.Games;
using Windows.Win32.Storage.FileSystem;
using static System.IO.Path;
using static Windows.Win32.Storage.FileSystem.FILE_FLAGS_AND_ATTRIBUTES;

namespace Touhou.Compat.Tool.Patches.Metadata;

sealed class Neopatch : Patch<Neopatch, Games.Neopatch>
{
    public override string ToString() => "neopatch";

    readonly Task<List<ZipArchiveEntry>> _task;

    private protected override string Uri => "https://github.com/astral4/neopatch/releases/latest/download/neopatch.zip";

    public Neopatch() => _task = Task.Run(async () =>
    {
        List<ZipArchiveEntry> files = [];

        MemoryStream stream = new(await Bytes, false);
        ZipArchive archive = new(stream, ZipArchiveMode.Read);

        foreach (var file in archive.Entries)
        {
            var flags = (FILE_FLAGS_AND_ATTRIBUTES)file.ExternalAttributes;
            if (!flags.HasFlag(FILE_ATTRIBUTE_DIRECTORY)) files.Add(file);
        }
        return files;
    });

    private protected override Task OnInstallAsync(Game game) => Task.Run(async () =>
    {
        foreach (var file in await _task)
        {
            var path = Combine(game.Folder, file.Name);
            file.ExtractToFile(path, true);
        }
    });
}