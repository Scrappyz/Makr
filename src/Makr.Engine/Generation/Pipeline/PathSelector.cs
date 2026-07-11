using Makr.Engine.Generation.Models;
using Makr.Engine.Manifest.Models;
using Microsoft.Extensions.FileSystemGlobbing;
using Microsoft.Extensions.FileSystemGlobbing.Abstractions;
using IOPath = System.IO.Path;

namespace Makr.Engine.Generation.Pipeline
{
    public sealed class PathSelector
    {
        public List<string> GetPaths(string rootPath, List<string> Include, List<string> Exclude)
        {
            // Remove duplicate patterns
            Include = Include.Distinct().ToList();
            Exclude = Exclude.Distinct().ToList();

            var matcher = new Matcher();

            matcher.AddIncludePatterns(Include);
            matcher.AddExcludePatterns(Exclude);

            var allEntries = Directory.GetFileSystemEntries(rootPath, "*", SearchOption.AllDirectories);
            List<string> result = new();

            foreach (var entry in allEntries)
            {
                string relativePath = IOPath.GetRelativePath(rootPath, entry)
                    .Replace('\\', '/');

                if (matcher.Match(relativePath).HasMatches)
                {
                    result.Add(relativePath);
                }
            }

            return result;
        }

        public List<string> FilterPaths(List<string> paths, List<string> Include, List<string> Exclude)
        {
            // Remove duplicate patterns
            Include = Include.Distinct().ToList();
            Exclude = Exclude.Distinct().ToList();

            var matcher = new Matcher();

            matcher.AddIncludePatterns(Include);
            matcher.AddExcludePatterns(Exclude);

            List<string> result = new();
            foreach (var path in paths)
            {
                if (matcher.Match(path).HasMatches)
                {
                    result.Add(path);
                }
            }

            return result;
        }

        public List<string> SortByDepth(List<string> paths, char separator)
        {
            List<(int, string)> sortedPaths = CountSeparator(paths, separator);
            return sortedPaths.OrderBy(p => p.Item1).Select(p => p.Item2).ToList();
        }

        public List<string> SortByDepth(List<string> paths)
        {
            return SortByDepth(paths, '\0');
        }

        public List<string> SortByDepthDescending(List<string> paths, char separator)
        {
            List<(int, string)> sortedPaths = CountSeparator(paths, separator);
            return sortedPaths.OrderByDescending(p => p.Item1).Select(p => p.Item2).ToList();
        }

        public List<string> SortByDepthDescending(List<string> paths)
        {
            return SortByDepthDescending(paths, '\0');
        }

        public string NormalizePath(string path)
        {
            path = IOPath.TrimEndingDirectorySeparator(path);
            return path
                    .Replace('\\', IOPath.DirectorySeparatorChar)
                    .Replace('/', IOPath.DirectorySeparatorChar);
        }

        // Splits the path by the specified separator and counts the number of segments
        private List<(int, string)> CountSeparator(List<string> paths, char separator)
        {
            char compareSeparator = IOPath.DirectorySeparatorChar;
            if (separator != '\0')
                compareSeparator = separator;

            List<(int, string)> sortedPaths = new List<(int, string)>();
            foreach (var path in paths)
            {
                int separatorCount = path.Count(c => c == compareSeparator);
                if (path.EndsWith(compareSeparator))
                    separatorCount--;
                sortedPaths.Add((separatorCount, path));
            }

            return sortedPaths;
        }
    }
}

