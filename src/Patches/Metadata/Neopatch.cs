using System.Collections.ObjectModel;
using System.IO;
using System.IO.Compression;
using System.Threading.Tasks;
using Touhou.Compat.Tool.Games;
using static System.IO.Compression.ZipArchiveMode;
using static System.IO.Path;

namespace Touhou.Compat.Tool.Patches.Metadata;

sealed class Neopatch : Patch<Neopatch, Games.Neopatch>
{
    public override string ToString() => "neopatch";

    readonly Task<ReadOnlyCollection<ZipArchiveEntry>> _task;

    private protected override string Uri => "https://github.com/astral4/neopatch/releases/latest/download/neopatch.zip";

    public Neopatch() => _task = Task.Run(async () =>
    {
        MemoryStream stream = new(await Bytes, false);
        return new ZipArchive(stream, Read).Entries;
    });

    private protected override Task OnInstallAsync(Game game) => Task.Run(async () =>
    {
        foreach (var file in await _task)
        {
            switch (file.Name)
            {
                case "dinput8.dll":
                case "neopatch.ini":
                    file.ExtractToFile(Combine(game.Folder, file.Name));
                    break;
            }
        }
    });
}