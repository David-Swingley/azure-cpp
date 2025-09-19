using System.Collections.Generic;

using CPP.Frontend.Models.Files;

namespace CPP.Frontend.Options
{
    public class CompletePostersOptions
    {
        public static readonly string SectionKey = "completePosters";

        public List<State> States { get; init; } = new();

        public State Federal { get; init; }

        public State FederalContractors { get; init; }
    }
}
