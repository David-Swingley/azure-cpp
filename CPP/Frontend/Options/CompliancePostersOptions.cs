using System.Collections.Generic;

using CPP.Frontend.Models.Files;

namespace CPP.Frontend.Options
{
    public class CompliancePostersOptions
    {
        public static readonly string SectionKey = "compliancePosters";

        public List<State> States { get; init; } = new();
    }
}
