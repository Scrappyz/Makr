using System;
using System.Collections.Generic;
using System.Text;

namespace Makr.Engine.Shared.Utilities
{
    public static class PathUtils
    {
        public static int GetPathDepth(string path)
        {
            return path.Count(c => c == '/' || c == '\\');
        }

        public static string NormalizePath(string path)
        {
            path = Path.TrimEndingDirectorySeparator(path);
            return path
                    .Replace('\\', Path.DirectorySeparatorChar)
                    .Replace('/', Path.DirectorySeparatorChar);
        }
    }
}
