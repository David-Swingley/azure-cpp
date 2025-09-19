using System.Collections.Generic;

using CPP.Frontend.Models.Files;

namespace CPP.Frontend.Options
{
    public class FederalContractorsOptions
    {
        public static readonly string SectionKey = "federalContractors";

        public List<Poster> Posters { get; init; } = new();
    }
}
