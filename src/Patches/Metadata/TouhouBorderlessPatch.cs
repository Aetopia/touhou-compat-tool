using System.IO;
using System.Threading.Tasks;
using Touhou.Compat.Tool.Extensions;
using Touhou.Compat.Tool.Games;
using static System.IO.Path;

namespace Touhou.Compat.Tool.Patches.Metadata;

sealed class TouhouBorderlessPatch : Patch<TouhouBorderlessPatch, Games.All>
{
    public override string ToString() => "Touhou Borderless Patch";
    private protected override string Uri => "https://github.com/Aetopia/touhou-borderless-patch/releases/latest/download/dinput8.dll";

    private protected override Task OnInstallAsync(Game game)
    {
        var path = Combine(game.Folder, "dinput8.dll");

        var task1 = Direct3D8To9._.InstallAsync(game);
        var task2 = File.WriteAllBytesAsync(path, Bytes);

        return Task.WhenAll(task1, task2);
    }
}