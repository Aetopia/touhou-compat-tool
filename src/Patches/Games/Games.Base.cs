using System;
using System.Reflection;
using System.Threading.Tasks;
using Touhou.Compat.Tool.Games;
using static System.Reflection.Assembly;

namespace Touhou.Compat.Tool.Patches;

partial class Games
{
    internal sealed class Neopatch : Games<Neopatch>.Network;
    internal sealed class OpenInputLagPatch : Games<OpenInputLagPatch>.Network;
}

partial class Games
{
    internal sealed class All : Games<All>
    {
        internal override async Task<bool> SupportsAsync(Game game) => true;
    }
}

abstract partial class Games
{
    private protected Games() { }

    internal abstract Task<bool> SupportsAsync(Game game);

    static Games() => Assembly = GetExecutingAssembly();

    private protected static Assembly Assembly { get; }
}

abstract partial class Games<TSelf> : Games where TSelf : Games<TSelf>, new()
{
    internal static readonly TSelf _ = new();

    private protected Games()
    {
        if (_ is null) return;
        throw new InvalidOperationException();
    }
}
