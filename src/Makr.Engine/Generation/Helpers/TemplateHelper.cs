using System;
using System.Collections.Generic;
using System.Text;

namespace Makr.Engine.Generation.Helpers
{
    public class TemplateHelper
    {
        public static string GetTemplateManifestPath(string templatePath)
        {
            return Path.GetFullPath(Path.Combine(templatePath, ".makr", "manifest.json"));
        }

        public static string ConcatenateMultilineString(List<string> strs)
        {
            string result = string.Empty;
            for (int i = 0; i < strs.Count; i++)
            {
                result += strs[i];

                if (i == strs.Count - 1)
                    continue;

                result += Environment.NewLine;
            }
            return result;
        }
    }
}
