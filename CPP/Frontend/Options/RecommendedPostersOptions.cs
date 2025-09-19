using System.Collections.Generic;

using CPP.Frontend.Models.Files;

namespace CPP.Frontend.Options
{
    public class RecommendedPostersOptions
    {
        public static readonly string SectionKey = "recommendedPosters";

        public List<State> States { get; init; } = new();
    }
}
