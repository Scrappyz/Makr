using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Makr.Engine.Shared.Constants
{
    public static class MakrJsonOptions
    {
        public static JsonSerializerOptions Default { get; } = new()
        {
            PropertyNameCaseInsensitive = true
        };
    }
}
