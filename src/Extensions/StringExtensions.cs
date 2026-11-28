using System;

namespace Touhou.Compat.Tool.Extensions;

static class StringExtensions
{
    extension(string @this)
    {
        internal bool Contains(string value, StringComparison type)
        {
            return @this.IndexOf(value, type) >= 0;
        }
    }
}