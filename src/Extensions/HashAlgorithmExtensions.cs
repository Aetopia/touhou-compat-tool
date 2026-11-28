using System;
using System.IO;
using System.Security.Cryptography;

namespace Touhou.Compat.Tool.Extensions;

static class HashAlgorithmExtensions
{
    extension<T>(T @this) where T : HashAlgorithm
    {
        internal string ComputeHash(string path)
        {
            using var stream = File.OpenRead(path);
            var bytes = @this.ComputeHash(stream);

            var hash = BitConverter.ToString(bytes);
            return hash.Replace("-", string.Empty);
        }
    }
}