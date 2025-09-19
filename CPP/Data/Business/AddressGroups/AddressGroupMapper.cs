namespace CPP.Data.Business.AddressGroups
{
    public static class AddressGroupMapper
    {
        public static AddressGroup Map(DB.Entities.AddressGroup ag)
        {
            return new AddressGroup
            {
                AddressGroupId = ag.AddressGroupId,
                CustomerId = ag.CustomerId,
                Name = ag.Name,
                BillToEmail = ag.BillToEmail,
                BillToEmailCC1 = ag.BillToEmailCC1,
                BillToEmailCC2 = ag.BillToEmailCC2,
                BillToEmailCC3 = ag.BillToEmailCC3,
                BillToEmailCC4 = ag.BillToEmailCC4,
                BillToEmailCC5 = ag.BillToEmailCC5,
            };
        }

        public static DB.Entities.AddressGroup Map(AddressGroup ag)
        {
            return new DB.Entities.AddressGroup
            {
                AddressGroupId = ag.AddressGroupId,
                CustomerId = ag.CustomerId,
                Name = ag.Name,
                BillToEmail = ag.BillToEmail,
                BillToEmailCC1 = ag.BillToEmailCC1,
                BillToEmailCC2 = ag.BillToEmailCC2,
                BillToEmailCC3 = ag.BillToEmailCC3,
                BillToEmailCC4 = ag.BillToEmailCC4,
                BillToEmailCC5 = ag.BillToEmailCC5,
            };
        }
    }
}
