namespace CPP.Data.Business.BillingTerms
{
    public static class BillingTermMapper
    {
        public static BillingTerm Map(DB.Entities.BillingTerm bt)
        {
            return new BillingTerm
            {
                BillingTermId = bt.BillingTermId,
                Name = bt.Name,
                Key = bt.Key,
                Order = bt.Order,
            };
        }

        public static DB.Entities.BillingTerm Map(BillingTerm bt)
        {
            return new DB.Entities.BillingTerm
            {
                BillingTermId = bt.BillingTermId,
                Name = bt.Name,
                Key = bt.Key,
                Order = bt.Order,
            };
        }
    }
}
