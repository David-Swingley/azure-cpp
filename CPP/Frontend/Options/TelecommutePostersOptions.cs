using System.Collections.Generic;

using CPP.Frontend.Models.Files;

namespace CPP.Frontend.Options
{
    public class TelecommutePostersOptions
    {
        public static readonly string SectionKey = "telecommutePosters";

        public List<State> States { get; init; } = new();
    }
}
