using System;
using System.IO;
using System.Threading.Tasks;
using static System.IO.Directory;
using static System.IO.SearchOption;

namespace Touhou.Compat.Tool.Extensions;

static class SearchOptionExtensions
{
    extension(SearchOption @this)
    {
        void Enumerate(string path, string pattern, Action<string> callback)
        {
            void Enumerate(string path)
            {
                try
                {
                    var files = EnumerateFiles(path, pattern, TopDirectoryOnly);
                    foreach (var file in files) callback(file);

                    if (@this is TopDirectoryOnly)
                        return;

                    var directories = EnumerateDirectories(path, "*", TopDirectoryOnly);
                    Parallel.ForEach(directories, Enumerate);
                }
                catch (PathTooLongException) { }
                catch (UnauthorizedAccessException) { }
            }
            Enumerate(path);
        }

        internal Task EnumerateAsync(string path, string pattern, Action<string> callback)
        {
            return Task.Run(() => @this.Enumerate(path, pattern, callback));
        }
    }
}