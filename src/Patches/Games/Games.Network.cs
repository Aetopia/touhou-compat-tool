using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Touhou.Compat.Tool.Extensions;
using Touhou.Compat.Tool.Games;

namespace Touhou.Compat.Tool.Patches;

abstract partial class Games<TSelf>
{
    internal abstract partial class Network : Games<TSelf>
    {
        const string Uri = "https://raw.githubusercontent.com/Aetopia/touhou-compat-tool-metadata/refs/heads/main/v1/{0}.json";

        static readonly Task<Metadata> s_task = Task.Run(async () =>
        {
            var uri = string.Format(Uri, typeof(TSelf).Name);
            using var stream = await HttpClient.GetStreamAsync(uri);
            return JsonSerializer.Deserialize<Metadata>(stream)!;
        });

        internal override async Task<bool> SupportsAsync(Game game)
        {
            if (!game.Info.IsRecommended)
                return false;

            if (!game.Info.IsOriginal)
                return false;

            var (types, games) = await s_task;

            if (game.Info.IsSteam && !types["steam"])
                return false;

            if (games.TryGetValue(game.Info.Id, out var version))
                return game.Info.Version == version;

            return false;
        }
    }
}

abstract partial class Games<TSelf>
{
    partial class Network
    {
        sealed class Metadata
        {
            [JsonConstructor]
            internal Metadata(Dictionary<string, bool> types, Dictionary<string, string> games)
            {
                (Types, Games) = (types, games);
            }

            [JsonProperty("types")]
            internal Dictionary<string, bool> Types { get; }

            [JsonProperty("games")]
            internal Dictionary<string, string> Games { get; }

            internal void Deconstruct(out Dictionary<string, bool> types, out Dictionary<string, string> games)
            {
                (types, games) = (Types, Games);
            }
        }
    }
}
