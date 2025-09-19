using System.Collections.Generic;

using CPP.Frontend.Models.Files;

namespace CPP.Frontend.Options
{
    public class FillInPostersOptions
    {
        public static readonly string SectionKey = "fillInPosters";

        public List<State> States { get; init; } = new();
    }
}
