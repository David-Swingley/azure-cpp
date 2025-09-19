using System.Collections.Generic;
using CPP.Data.Business.Generic;
using CPP.Data.Business.Lookups;

namespace CPP.Data.Business.Validation
{
    public class InstallmentFrequencyValidationAttribute : LookupValidation
    {
        public override List<LookupItem> GetLookupItems(LookupsRepo lookupsRepo)
        {
            return lookupsRepo?.InstallmentFrequency();
        }
    }
}
