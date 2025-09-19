using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using CPP.Data.Business.Generic;
using CPP.Data.Business.Lookups;

namespace CPP.Data.Business.Validation
{
    public class ShipMethodValidationAttribute : LookupValidation
    {
        public override List<LookupItem>? GetLookupItems(LookupsRepo lookupsRepo)
        {
            return lookupsRepo?.ShippingMethods();
        }
    }
}