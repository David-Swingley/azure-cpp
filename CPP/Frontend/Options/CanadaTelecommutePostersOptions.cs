using System.Collections.Generic;

using CPP.Frontend.Models.Files;

namespace CPP.Frontend.Options
{
    public class CanadaTelecommutePostersOptions
    {
        public static readonly string SectionKey = "canadaTelecommutePosters";

        public List<State> States { get; init; } = new();
    }
}
