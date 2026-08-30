using Makr.Engine.Generation.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Makr.Engine.Generation.Helpers
{
    public sealed class ModifierTargetPathParser
    {
        public static List<ModifierTargetSegment> FromString(string targetPath)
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

            return result;
        }
    }
}
