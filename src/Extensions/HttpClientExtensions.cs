using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using static System.Net.DecompressionMethods;

namespace Touhou.Compat.Tool.Extensions;

static class HttpClientExtensions
{
    static readonly HttpClient s_client = new(new HttpClientHandler
    {
        AutomaticDecompression = GZip | Deflate
    }, true);

    extension(HttpClient)
    {
        internal static Task<Stream> GetStreamAsync(string uri)
        {
            return s_client.GetStreamAsync(uri);
        }

        internal static Task<byte[]> GetByteArrayAsync(string uri)
        {
            return s_client.GetByteArrayAsync(uri);
        }
    }
}