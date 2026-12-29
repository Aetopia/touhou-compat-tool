using System.Collections.ObjectModel;
using System.IO;
using System.IO.Compression;
using System.Threading.Tasks;
using Touhou.Compat.Tool.Games;
using static System.IO.Compression.ZipArchiveMode;
using static System.IO.Path;

namespace Touhou.Compat.Tool.Patches.Metadata;

sealed class OpenInputLagPatch : Patch<OpenInputLagPatch, Games.OpenInputLagPatch>
{
    public override string ToString() => "OpenInputLagPatch";

    readonly Task<ReadOnlyCollection<ZipArchiveEntry>> _task;

    private protected override string Uri => "https://maribelhearn.com/mirror/OpenInputLagPatch.zip";

    public OpenInputLagPatch() => _task = Task.Run(async () =>
    {
        MemoryStream stream = new(await Bytes, false);
        return new ZipArchive(stream, Read).Entries;
    });

    private protected override async Task OnInstallAsync(Game game)
    {
        await Task.WhenAll(Direct3D8To9._.InstallAsync(game), Task.Run(async () =>
        {
            foreach (var file in await _task)
            {
                string path;

                switch (file.Name)
                {
                    case "openinputlagpatch.dll":
                        path = Combine(game.Folder, "dinput8.dll");
                        break;

                    case "openinputlagpatch.ini":
                        path = Combine(game.Folder, file.Name);
                        break;

                    default:
                        continue;
                }

                file.ExtractToFile(path, true);
            }
        }));
    }
}