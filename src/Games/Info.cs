using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Touhou.Compat.Tool.Extensions;
using static System.StringComparison;

namespace Touhou.Compat.Tool.Games;

sealed class Info
{
    const string Uri = "https://mirrors.thpatch.net/nmlgc/base_tsa/versions.js";

    sealed class Versions
    {
        [JsonConstructor]
        internal Versions(Dictionary<uint, JToken[]> sizes, Dictionary<string, JToken[]> hashes)
        {
            (Sizes, Hashes) = (sizes, hashes);
        }

        [JsonProperty("sizes")]
        internal Dictionary<uint, JToken[]> Sizes { get; }

        [JsonProperty("hashes")]
        internal Dictionary<string, JToken[]> Hashes { get; }
    }

    internal string Id { get; }
    internal string Version { get; }

    internal bool IsSteam { get; }
    internal bool IsOriginal { get; }
    internal bool IsRecommended { get; }

    Info(string id, string version, bool isSteam, bool isOriginal, bool isRecommended)
    {
        (Id, Version, IsSteam, IsOriginal, IsRecommended) = (id, version, isSteam, isOriginal, isRecommended);
    }

    internal static Task<(Dictionary<string, Info>, Dictionary<uint, JToken[]>)> GetAsync() => Task.Run(async () =>
    {
        using var stream = await HttpClient.GetStreamAsync(Uri);
        var versions = JsonSerializer.Deserialize<Versions>(stream)!;

        Dictionary<string, Info> hashes = [];

        foreach (var hash in versions.Hashes)
        {
            var id = hash.Value[0].Value<string>()!;
            var version = hash.Value[1].Value<string>()!;
            var description = hash.Value[2].Value<string>()!;

            if (id.Contains("custom", OrdinalIgnoreCase))
                continue;

            var isSteam = description.Contains("steam", OrdinalIgnoreCase);
            var isOriginal = description.Contains("original", OrdinalIgnoreCase);
            var isRecommended = !description.Contains("(not recommended)", OrdinalIgnoreCase);

            var key = hash.Key.ToUpperInvariant();
            Info value = new(id, version, isSteam, isOriginal, isRecommended);

            hashes.Add(key, value);
        }

        return (hashes, versions.Sizes);
    });
}