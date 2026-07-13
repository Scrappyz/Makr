using Makr.Engine.Diagnostic.Interfaces;
using Makr.Engine.Generation.Models;
using Makr.Engine.Manifest.Models;
using Makr.Engine.Shared.Enums;
using Makr.Engine.Shared.Utilities;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Makr.Engine.Generation.Pipeline
{
    public sealed class Interpolator
    {
        public string Prefix { get; set; } = string.Empty;
        public string Suffix { get; set; } = string.Empty;
        
        private List<InterpolationEntry> _interpolationEntries = new List<InterpolationEntry>();

        private readonly PathSelector _pathSelector = new PathSelector();

        private IDiagnosticWriter? _diagnostics;

        public Interpolator() { }

        public Interpolator(string prefix, string suffix)
        {
            Prefix = prefix;
            Suffix = suffix;
        }

        public Interpolator(string prefix, string suffix, IDiagnosticWriter? diagnostics)
        {
            Prefix = prefix;
            Suffix = suffix;
            _diagnostics = diagnostics;
        }

        public Interpolator(string prefix, string suffix, List<InterpolationEntry> interpolationEntries)
        {
            Prefix = prefix;
            Suffix = suffix;
            _interpolationEntries = interpolationEntries;
        }

        public void SetInterpolationEntries(string rootPath, List<TemplateInterpolationTarget> interpolationTargets)
        {
            foreach (var target in interpolationTargets)
            {
                HashSet<string> contentPaths = _pathSelector.GetPaths(rootPath, target.Contents.Include, target.Contents.Exclude).ToHashSet();
                HashSet<string> filenamePaths = _pathSelector.GetPaths(rootPath, target.Filenames.Include, target.Filenames.Exclude).ToHashSet();

                HashSet<string> combinedPaths = contentPaths.Union(filenamePaths).ToHashSet();
                foreach (var path in combinedPaths)
                {
                    bool isInterpolateContent = contentPaths.Contains(path);
                    bool isInterpolateFilename = filenamePaths.Contains(path);

                    _interpolationEntries.Add(new InterpolationEntry
                    {
                        Path = path,
                        InterpolateContent = isInterpolateContent,
                        InterpolateFilename = isInterpolateFilename,
                        Parameters = target.Parameters.ToHashSet()
                    });
                }
            }

            _interpolationEntries = _interpolationEntries
                .OrderByDescending(e => PathUtils.GetPathDepth(Path.TrimEndingDirectorySeparator(e.Path)))
                .ToList();

            _interpolationEntries.ForEach(
                e => e.Path = Path.GetFullPath(Path.Combine(rootPath, e.Path))
            );
        }

        public void InterpolateEntries(Dictionary<string, string> parameters)
        {
            Regex regex = CreateInterpolationRegex(parameters.Keys);

            foreach (var entry in _interpolationEntries)
            {
                string path = entry.Path;

                bool isExists = FilesystemUtils.Exists(path);

                if (!isExists)
                    continue;

                PathType? pathType = FilesystemUtils.GetPathType(path);
                FileType? fileType = FilesystemUtils.GetFileType(path);

                bool isInterpolateContent = entry.InterpolateContent && 
                    pathType.HasValue && 
                    pathType.Value == PathType.File && 
                    fileType.HasValue && 
                    fileType.Value == FileType.Text;

                bool isInterpolateFilename = entry.InterpolateFilename;

                if (isInterpolateContent)
                {
                    string content = File.ReadAllText(path);
                    string interpolatedContent = Interpolator.Interpolate(content, Prefix, Suffix, parameters, regex);
                    File.WriteAllText(path, interpolatedContent);
                }

                if (isInterpolateFilename)
                {
                    string fileName = Path.GetFileName(path);
                    string newFileName = Interpolate(fileName, Prefix, Suffix, parameters, regex);

                    if (fileName != newFileName)
                        FilesystemUtils.Rename(path, newFileName);
                }
            }
        }

        public static string Interpolate(string str, string prefix, string suffix, Dictionary<string, string> parameters)
        {
            if (string.IsNullOrEmpty(str) || !IsValidPrefixSuffix(prefix, suffix) || parameters.Count == 0)
                return str;

            Regex regex = CreateInterpolationRegex(prefix, suffix, parameters.Keys);

            return regex.Replace(str, match => parameters[RemovePrefixSuffix(match.Value, prefix, suffix)]);
        }

        public static string Interpolate(string str, string prefix, string suffix, Dictionary<string, string> parameters, Regex regex)
        {
            if (string.IsNullOrEmpty(str) || !IsValidPrefixSuffix(prefix, suffix) || parameters.Count == 0)
                return str;

            return regex.Replace(str, match => parameters[RemovePrefixSuffix(match.Value, prefix, suffix)]);
        }

        public static string ToString(object? val)
        {
            if (val == null)
                return "";

            switch (val)
            {
                case string s: return s;
                case bool b: return b ? "true" : "false";
                case char c: return c.ToString();
                case IFormattable formattable:
                    return formattable.ToString(null, CultureInfo.InvariantCulture);
                default:
                    return val.ToString() ?? "";
            }
        }

        private Regex CreateInterpolationRegex(IEnumerable<string> keys)
        {
            string pattern = string.Join("|", keys
                .OrderByDescending(k => k.Length)
                .Select(k => Regex.Escape($"{Prefix}{k}{Suffix}"))
            );
            return new Regex(pattern);
        }

        private static Regex CreateInterpolationRegex(string prefix, string suffix, IEnumerable<string> keys)
        {
            string pattern = string.Join("|", keys
                .OrderByDescending(k => k.Length)
                .Select(k => Regex.Escape($"{prefix}{k}{suffix}"))
            );
            return new Regex(pattern);
        }

        private static Regex CreateInterpolationRegex(string prefix, string suffix, List<string> keys)
        {
            string pattern = string.Join("|", keys
                .OrderByDescending(k => k.Length)
                .Select(k => Regex.Escape($"{prefix}{k}{suffix}"))
            );
            return new Regex(pattern);
        }

        private static string RemovePrefixSuffix(string str, string prefix, string suffix)
        {
            if (str.StartsWith(prefix) && str.EndsWith(suffix))
            {
                return str[(prefix.Length)..(str.Length - suffix.Length)];
            }
            return str;
        }

        public bool IsValidPrefixSuffix()
        {
            if (string.IsNullOrWhiteSpace(Prefix) || string.IsNullOrWhiteSpace(Suffix))
                return false;

            return true;
        }

        public static bool IsValidPrefixSuffix(string prefix, string suffix)
        {
            if (string.IsNullOrWhiteSpace(prefix) || string.IsNullOrWhiteSpace(suffix))
                return false;

            return true;
        }
    }
}
