using System.Collections.Generic;
using Newtonsoft.Json;
using Touhou.Compat.Tool.Extensions;
using Touhou.Compat.Tool.Games;

namespace Touhou.Compat.Tool.Patches;

abstract partial class Games<TSelf>
{
    internal abstract class Disk : Games<TSelf>
    {
        static readonly Dictionary<string, string> s_games;

        static Disk()
        {
            var name = $"{typeof(TSelf).Name}.json";
            using var stream = Assembly.GetManifestResourceStream(name);
            s_games = JsonSerializer.Deserialize<Dictionary<string, string>>(stream)!;
        }

        internal override bool Supports(Game game)
        {
            if (!game.Info.IsRecommended || !game.Info.IsOriginal)
                return false;

            if (game.Info.IsSteam)
                return false;

            if (s_games.TryGetValue(game.Info.Id, out var version))
                return game.Info.Version == version;

            return false;
        }
    }
}