using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using Touhou.Compat.Tool.Extensions;
using Touhou.Compat.Tool.Games;
using static System.IO.Path;

namespace Touhou.Compat.Tool.Patches;

abstract class Patch
{
    static readonly List<string> s_files = [];

    static Patch()
    {
        s_files.Add("d3d8.dll");
        s_files.Add("d3d9.dll");
        s_files.Add("dinput8.dll");
        s_files.Add("neopatch.ini");
        s_files.Add("oilp_loader.exe");
        s_files.Add("openinputlagpatch.dll");
        s_files.Add("openinputlagpatch.ini");
    }

    private protected Patch()
    {
        Bytes = HttpClient.GetByteArrayAsync(Uri);
    }

    private protected Task<byte[]> Bytes { get; }
    private protected abstract string Uri { get; }

    private protected abstract Task OnInstallAsync(Game game);
    private protected abstract Task<bool> OnSupportsAsync(Game game);

    internal async Task InstallAsync(Game game)
    {
        if (await SupportsAsync(game))
            await OnInstallAsync(game);
    }

    internal static Task UninstallAsync(Game game)
    {
        List<Task> tasks = [with(s_files.Count)];

        foreach (var file in s_files)
        {
            var path = Combine(game.Folder, file);
            tasks.Add(File.TryDeleteAsync(path));
        }

        return Task.WhenAll(tasks);
    }

    internal async Task<bool> SupportsAsync(Game game)
    {
        return File.Exists(game.File) && await OnSupportsAsync(game);
    }
}

abstract class Patch<TGames> : Patch where TGames : Games<TGames>, new()
{
    private protected override Task<bool> OnSupportsAsync(Game game)
    {
        return Games<TGames>._.SupportsAsync(game);
    }
}

abstract class Patch<TSelf, TGames> : Patch<TGames> where TSelf : Patch<TSelf, TGames>, new() where TGames : Games<TGames>, new()
{
    internal static readonly TSelf _ = new();

    private protected Patch()
    {
        if (_ is null) return;
        throw new InvalidOperationException();
    }
}