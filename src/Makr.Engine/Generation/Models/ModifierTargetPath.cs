using System;
using System.Collections.Generic;
using System.Text;

namespace Makr.Engine.Generation.Models
{
    public sealed class ModifierTargetPath
    {
        public string Path { get; init; } = string.Empty;

        public List<ModifierTargetSegment> Segments { get; init; } = [];

        public ModifierTargetPath() { }

        public ModifierTargetPath(string path, List<ModifierTargetSegment> segments)
        {
            Path = path;
            Segments = segments;
        }

        public static ModifierTargetPath FromString(string targetPath)
        {
            List<ModifierTargetSegment> result = new List<ModifierTargetSegment>();

            List<string> paths = targetPath.Split('.').ToList();
            foreach (string p in paths)
            {
                List<int> indexes = new List<int>();
                string path = string.Empty;

                int i = 0;
                while (i < p.Length)
                {
                    char ch = p[i];

                    if (ch == '[')
                        break;

                    path += p[i];
                    i++;
                }

                i++;
                string indexString = string.Empty;

                while (i < path.Length)
                {
                    char ch = path[i];

                    if (char.IsDigit(ch))
                    {
                        indexString += ch;
                    }
                    else if (ch == ']')
                    {
                        if (int.TryParse(indexString, out int index))
                        {
                            indexes.Add(index);
                        }
                        indexString = string.Empty;
                    }

                    i++;
                }

                result.Add(new ModifierTargetSegment(path, indexes));
            }

            return new ModifierTargetPath
            {
                Path = string.Join(".", result.Select(s => s.Path)),
                Segments = result
            };
        }
    }
}
