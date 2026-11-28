using System.IO;
using System.Threading.Tasks;
using static System.IO.FileMode;
using static System.IO.FileOptions;
using static System.IO.FileShare;

namespace Touhou.Compat.Tool.Extensions;

static class FileExtensions
{
    extension(File)
    {
        internal static async Task TryDeleteAsync(string path)
        {
            try
            {
                using FileStream stream = new(path, Open, FileAccess.Read, Delete, 1, Asynchronous | DeleteOnClose);
                await stream.FlushAsync();
            }
            catch { }
        }

        static async Task WriteAllBytesAsync(string path, byte[] bytes)
        {
            using var stream = File.Create(path);
            await stream.WriteAsync(bytes, 0, bytes.Length);
        }

        internal static async Task WriteAllBytesAsync(string path, Task<byte[]> task)
        {
            await File.WriteAllBytesAsync(path, await task);
        }
    }
}