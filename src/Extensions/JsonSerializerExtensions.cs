using System.IO;
using Newtonsoft.Json;

namespace Touhou.Compat.Tool.Extensions;

static class JsonSerializerExtensions
{
    static readonly JsonSerializer s_serializer = new();

    extension(JsonSerializer)
    {
        internal static T? Deserialize<T>(Stream stream)
        {
            using StreamReader reader = new(stream);
            using JsonTextReader json = new(reader);
            return s_serializer.Deserialize<T>(json);
        }
    }
}